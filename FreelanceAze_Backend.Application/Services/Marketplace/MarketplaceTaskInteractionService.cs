using FreelanceAze_Backend.Application.DTOs.Marketplace;
using FreelanceAze_Backend.Application.Common.Workspace;
using FreelanceAze_Backend.Application.Interfaces.Infrastructure;
using FreelanceAze_Backend.Application.Interfaces.Repositories;
using FreelanceAze_Backend.Application.Interfaces.Services.Workspace;
using FreelanceAze_Backend.Domain.Entities;

namespace FreelanceAze_Backend.Application.Services.Marketplace;

public sealed class MarketplaceTaskInteractionService
{
    private readonly IConversationRepository _conversationRepository;
    private readonly IMarketplaceCatalogRepository _marketplaceCatalogRepository;
    private readonly ISavedTalentRepository _savedTalentRepository;
    private readonly IWorkspaceNotificationRealtimeNotifier _workspaceNotificationRealtimeNotifier;
    private readonly IWorkspaceOrderDocumentService _workspaceOrderDocumentService;
    private readonly IWorkspacePortalRepository _workspacePortalRepository;
    private readonly IWorkspaceRealtimeNotifier _workspaceRealtimeNotifier;
    private readonly IUnitOfWork _unitOfWork;

    public MarketplaceTaskInteractionService(
        IMarketplaceCatalogRepository marketplaceCatalogRepository,
        ISavedTalentRepository savedTalentRepository,
        IWorkspacePortalRepository workspacePortalRepository,
        IConversationRepository conversationRepository,
        IWorkspaceRealtimeNotifier workspaceRealtimeNotifier,
        IWorkspaceNotificationRealtimeNotifier workspaceNotificationRealtimeNotifier,
        IWorkspaceOrderDocumentService workspaceOrderDocumentService,
        IUnitOfWork unitOfWork)
    {
        _marketplaceCatalogRepository = marketplaceCatalogRepository;
        _savedTalentRepository = savedTalentRepository;
        _workspacePortalRepository = workspacePortalRepository;
        _conversationRepository = conversationRepository;
        _workspaceRealtimeNotifier = workspaceRealtimeNotifier;
        _workspaceNotificationRealtimeNotifier = workspaceNotificationRealtimeNotifier;
        _workspaceOrderDocumentService = workspaceOrderDocumentService;
        _unitOfWork = unitOfWork;
    }

    public async Task<SavedTalentResponseDto> ToggleSavedTalentAsync(string userId, Guid talentProfileId, bool isSaved)
    {
        var talentProfile = await _marketplaceCatalogRepository.GetTalentProfileByIdAsync(talentProfileId);
        if (talentProfile is null)
            throw new KeyNotFoundException("Member profile was not found.");

        var existing = await _savedTalentRepository.GetSavedTalentProfileByUserAndTalentAsync(userId, talentProfileId);

        if (isSaved && existing is null)
        {
            await _savedTalentRepository.AddSavedTalentProfileAsync(new SavedTalentProfile
            {
                UserId = userId,
                TalentProfileId = talentProfileId
            });

            await _unitOfWork.CommitAsync();
        }
        else if (!isSaved && existing is not null)
        {
            _savedTalentRepository.RemoveSavedTalentProfile(existing);
            await _unitOfWork.CommitAsync();
        }

        return new SavedTalentResponseDto
        {
            Id = talentProfileId,
            IsSaved = isSaved
        };
    }

    public async Task<StartTaskConversationResponseDto> StartTaskConversationAsync(
        string currentUserId,
        string slug,
        StartTaskConversationRequestDto request)
    {
        var requester = await _workspacePortalRepository.GetUserByIdAsync(currentUserId)
            ?? throw new KeyNotFoundException("User not found.");
        var normalizedRequest = request ?? new StartTaskConversationRequestDto();
        var action = MarketplaceContentSupport.NormalizeConversationAction(normalizedRequest.Action);

        if (string.Equals(action, "hire", StringComparison.OrdinalIgnoreCase))
        {
            EnsureTermsAccepted(normalizedRequest);
        }

        if (string.IsNullOrWhiteSpace(slug))
            throw new KeyNotFoundException("Task detail was not found.");

        var normalizedSlug = slug.Trim();
        var jobPost = await TryGetVisibleJobPostBySlugAsync(normalizedSlug);

        if (jobPost is not null)
        {
            return await StartJobConversationAsync(requester, jobPost, normalizedRequest, action);
        }

        var profiles = await _marketplaceCatalogRepository.GetTalentProfilesAsync();
        var profile = profiles.FirstOrDefault(item => string.Equals(MarketplaceContentSupport.BuildProfileSlug(item), normalizedSlug, StringComparison.OrdinalIgnoreCase));

        if (profile is null)
            throw new KeyNotFoundException("Task detail was not found.");

        return await StartProfileConversationAsync(requester, profile, normalizedRequest, action);
    }

    private async Task<JobPost?> TryGetVisibleJobPostBySlugAsync(string slug)
    {
        if (!MarketplaceContentSupport.TryExtractGuidFromSlug(slug, out var jobPostId))
        {
            return null;
        }

        var jobPost = await _marketplaceCatalogRepository.GetVisibleJobPostByIdAsync(jobPostId);
        if (jobPost is null)
        {
            return null;
        }

        return string.Equals(MarketplaceContentSupport.BuildJobSlug(jobPost), slug, StringComparison.OrdinalIgnoreCase)
            ? jobPost
            : null;
    }

    private async Task<StartTaskConversationResponseDto> StartProfileConversationAsync(
        AppUser requester,
        TalentProfile profile,
        StartTaskConversationRequestDto request,
        string action)
    {
        var currentUserId = requester.Id;
        var shouldCreateProposal = string.Equals(action, "hire", StringComparison.OrdinalIgnoreCase);

        if (profile.UserId == currentUserId)
            throw new InvalidOperationException("You cannot start a conversation with yourself.");

        var estimatedRate = MarketplaceContentSupport.EstimateHourlyRate(profile, profile.User);
        var selectedPackage = MarketplaceContentSupport.ResolveTaskPackage(estimatedRate, request.PackageKey);
        var conversation = await _conversationRepository.GetByParticipantPairAsync(currentUserId, profile.UserId);
        var createdNewConversation = conversation is null;

        if (conversation is null)
        {
            conversation = new Conversation
            {
                Title = $"{selectedPackage.Name} collaboration with {MarketplaceContentSupport.GetDisplayName(profile.User)}",
                Status = "Active",
                UserOneId = currentUserId,
                UserTwoId = profile.UserId,
                UserOneLastReadAt = DateTime.UtcNow
            };

            await _conversationRepository.AddAsync(conversation);
        }
        else
        {
            conversation.Status = "Active";

            if (conversation.UserOneId == currentUserId)
            {
                conversation.UserOneLastReadAt = DateTime.UtcNow;
            }
            else
            {
                conversation.UserTwoLastReadAt = DateTime.UtcNow;
            }

            _conversationRepository.Update(conversation);
        }

        WorkspaceProposal? proposal = null;
        var activatedPurchase = false;
        string documentStatus = string.Empty;
        string responseMessage;
        string? conversationMessage = null;
        WorkspaceNotification? currentUserNotification = null;
        WorkspaceNotification? ownerNotification = null;

        if (shouldCreateProposal)
        {
            proposal = await _workspacePortalRepository.GetWorkspaceProposalByUserAndTalentAsync(currentUserId, profile.Id);

            if (proposal is null)
            {
                await EnsureWalletBalanceAsync(currentUserId, selectedPackage.Price);

                proposal = new WorkspaceProposal
                {
                    UserId = currentUserId,
                    TalentProfileId = profile.Id,
                    ConversationId = conversation.Id,
                    Title = $"{selectedPackage.Name} collaboration - {profile.MainSkill}",
                    Amount = selectedPackage.Price,
                    Currency = "USD",
                    Status = "accepted",
                    OrderNumber = BuildOrderNumber(),
                    TermsAccepted = true,
                    TermsAcceptedAt = DateTime.UtcNow,
                    TermsVersion = NormalizeTermsVersion(request.TermsVersion)
                };

                await _workspacePortalRepository.AddWorkspaceProposalAsync(proposal);
                await CreateHireTransactionsAsync(
                    requester,
                    profile.User,
                    proposal.Title,
                    selectedPackage.Price);

                activatedPurchase = true;
            }
            else if (!MarketplaceContentSupport.IsPurchasedProposalStatus(proposal.Status))
            {
                await EnsureWalletBalanceAsync(currentUserId, selectedPackage.Price);

                proposal.ConversationId = conversation.Id;
                proposal.Title = $"{selectedPackage.Name} collaboration - {profile.MainSkill}";
                proposal.Amount = selectedPackage.Price;
                proposal.Currency = "USD";
                proposal.Status = "accepted";
                proposal.OrderNumber = string.IsNullOrWhiteSpace(proposal.OrderNumber) ? BuildOrderNumber() : proposal.OrderNumber;
                proposal.TermsAccepted = true;
                proposal.TermsAcceptedAt ??= DateTime.UtcNow;
                proposal.TermsVersion = NormalizeTermsVersion(request.TermsVersion);
                _workspacePortalRepository.UpdateWorkspaceProposal(proposal);

                await CreateHireTransactionsAsync(
                    requester,
                    profile.User,
                    proposal.Title,
                    selectedPackage.Price);

                activatedPurchase = true;
            }
            else if (proposal.ConversationId != conversation.Id)
            {
                proposal.ConversationId = conversation.Id;
                _workspacePortalRepository.UpdateWorkspaceProposal(proposal);
            }

            if (activatedPurchase)
            {
                conversationMessage =
                    $"Salam {MarketplaceContentSupport.GetDisplayName(profile.User)}, {selectedPackage.Name} xidmÉ™ti Ã¼Ã§Ã¼n sifariÅŸi tÉ™sdiqlÉ™dim. {MarketplaceContentSupport.FormatMoney(selectedPackage.Price)} mÉ™blÉ™ÄŸ balansÄ±mdan tutuldu vÉ™ É™mÉ™kdaÅŸlÄ±ÄŸa baÅŸlaya bilÉ™rik.";
                currentUserNotification = new WorkspaceNotification
                {
                    UserId = currentUserId,
                    Type = "payment",
                    Title = "SifariÅŸ yaradÄ±ldÄ±",
                    Message = $"{selectedPackage.Name} xidmÉ™ti Ã¼Ã§Ã¼n {MarketplaceContentSupport.FormatMoney(selectedPackage.Price)} balansÄ±nÄ±zdan Ã§Ä±xÄ±ldÄ± vÉ™ sifariÅŸiniz aktivlÉ™ÅŸdi."
                };
                ownerNotification = new WorkspaceNotification
                {
                    UserId = profile.UserId,
                    Type = "order",
                    Title = "Yeni sifariÅŸ qÉ™bul edildi",
                    Message = $"{MarketplaceContentSupport.GetDisplayName(requester)} sizin {selectedPackage.Name} xidmÉ™tinizi sifariÅŸ etdi."
                };
                responseMessage = "SifariÅŸ yaradÄ±ldÄ± vÉ™ mÉ™blÉ™ÄŸ balansÄ±nÄ±zdan Ã§Ä±xÄ±ldÄ±.";
            }
            else if (createdNewConversation)
            {
                conversationMessage =
                    $"Salam {MarketplaceContentSupport.GetDisplayName(profile.User)}, bu xidmÉ™t Ã¼zrÉ™ aktiv sifariÅŸimiz Ã¼Ã§Ã¼n chat-i yenidÉ™n aÃ§dÄ±m.";
                currentUserNotification = new WorkspaceNotification
                {
                    UserId = currentUserId,
                    Type = "order",
                    Title = "Aktiv sifariÅŸ Ã¼Ã§Ã¼n chat aÃ§Ä±ldÄ±",
                    Message = $"{MarketplaceContentSupport.GetDisplayName(profile.User)} ilÉ™ aktiv sifariÅŸiniz Ã¼zrÉ™ mesajlaÅŸma yenidÉ™n aÃ§Ä±ldÄ±."
                };
                ownerNotification = new WorkspaceNotification
                {
                    UserId = profile.UserId,
                    Type = "order",
                    Title = "Aktiv sifariÅŸ Ã¼Ã§Ã¼n yeni chat",
                    Message = $"{MarketplaceContentSupport.GetDisplayName(requester)} aktiv sifariÅŸiniz Ã¼zrÉ™ chat-i yenidÉ™n aÃ§dÄ±."
                };
                responseMessage = "SifariÅŸ artÄ±q aktiv idi, chat yenidÉ™n aÃ§Ä±ldÄ±.";
            }
            else
            {
                responseMessage = "Bu xidmÉ™t artÄ±q sifariÅŸlÉ™rinizdÉ™ aktivdir.";
            }
        }
        else if (createdNewConversation)
        {
            conversationMessage = $"Hello {MarketplaceContentSupport.GetDisplayName(profile.User)}, I would like to discuss your {profile.MainSkill} service.";
            currentUserNotification = new WorkspaceNotification
            {
                UserId = currentUserId,
                Type = "general",
                Title = "Conversation opened",
                Message = $"Chat with {MarketplaceContentSupport.GetDisplayName(profile.User)} is now open."
            };
            ownerNotification = new WorkspaceNotification
            {
                UserId = profile.UserId,
                Type = "general",
                Title = "New conversation",
                Message = $"{MarketplaceContentSupport.GetDisplayName(requester)} sent you a new chat request."
            };
            responseMessage = "Chat aÃ§Ä±ldÄ±.";
        }
        else
        {
            responseMessage = "Bu istifadÉ™Ã§i ilÉ™ chat artÄ±q aÃ§Ä±qdÄ±r.";
        }

        if (!string.IsNullOrWhiteSpace(conversationMessage))
        {
            await _conversationRepository.AddMessageAsync(new ConversationMessage
            {
                ConversationId = conversation.Id,
                SenderUserId = currentUserId,
                Text = conversationMessage
            });
        }

        if (currentUserNotification is not null)
        {
            await _workspacePortalRepository.AddWorkspaceNotificationAsync(currentUserNotification);
        }

        if (ownerNotification is not null)
        {
            await _workspacePortalRepository.AddWorkspaceNotificationAsync(ownerNotification);
        }

        await _unitOfWork.CommitAsync();

        if (shouldCreateProposal && proposal is not null)
        {
            documentStatus = await TryGenerateOrderDocumentAsync(proposal.Id, currentUserId);
        }

        if (createdNewConversation || activatedPurchase)
        {
            await _workspaceRealtimeNotifier.NotifyConversationUpdatedAsync(
                conversation.Id,
                new[] { currentUserId, profile.UserId });

            await _workspaceNotificationRealtimeNotifier.NotifyNotificationsChangedAsync(currentUserId);
            await _workspaceNotificationRealtimeNotifier.NotifyNotificationsChangedAsync(profile.UserId);
        }

        return new StartTaskConversationResponseDto
        {
            ConversationId = conversation.Id,
            ProposalId = proposal?.Id ?? Guid.Empty,
            CreatedNewConversation = createdNewConversation,
            Status = shouldCreateProposal
                ? proposal?.Status ?? "accepted"
                : "chat",
            Message = responseMessage,
            OrderNumber = proposal?.OrderNumber ?? string.Empty,
            DocumentStatus = string.IsNullOrWhiteSpace(documentStatus)
                ? proposal?.Documents.FirstOrDefault(item => !item.IsDeleted)?.Status ?? string.Empty
                : documentStatus
        };
    }

    private async Task<StartTaskConversationResponseDto> StartJobConversationAsync(
        AppUser requester,
        JobPost jobPost,
        StartTaskConversationRequestDto request,
        string action)
    {
        var currentUserId = requester.Id;
        var shouldCreateProposal = string.Equals(action, "hire", StringComparison.OrdinalIgnoreCase);

        if (jobPost.UserId == currentUserId)
            throw new InvalidOperationException("You cannot start a conversation with yourself.");

        var conversation = await _conversationRepository.GetByParticipantPairAsync(currentUserId, jobPost.UserId);
        var createdNewConversation = conversation is null;

        if (conversation is null)
        {
            conversation = new Conversation
            {
                Title = $"Job brief discussion: {jobPost.Title}",
                Status = "Active",
                UserOneId = currentUserId,
                UserTwoId = jobPost.UserId,
                UserOneLastReadAt = DateTime.UtcNow
            };

            await _conversationRepository.AddAsync(conversation);
        }
        else
        {
            conversation.Status = "Active";

            if (conversation.UserOneId == currentUserId)
            {
                conversation.UserOneLastReadAt = DateTime.UtcNow;
            }
            else
            {
                conversation.UserTwoLastReadAt = DateTime.UtcNow;
            }

            _conversationRepository.Update(conversation);
        }

        WorkspaceProposal? proposal = null;
        var activatedPurchase = false;
        string documentStatus = string.Empty;
        string responseMessage;
        string? conversationMessage = null;
        WorkspaceNotification? currentUserNotification = null;
        WorkspaceNotification? ownerNotification = null;

        if (shouldCreateProposal)
        {
            proposal = await _workspacePortalRepository.GetWorkspaceProposalByUserAndJobPostAsync(currentUserId, jobPost.Id);

            if (proposal is null)
            {
                await EnsureWalletBalanceAsync(currentUserId, jobPost.Budget);

                proposal = new WorkspaceProposal
                {
                    UserId = currentUserId,
                    JobPostId = jobPost.Id,
                    ConversationId = conversation.Id,
                    Title = jobPost.Title,
                    Amount = jobPost.Budget,
                    Currency = "USD",
                    Status = "accepted",
                    OrderNumber = BuildOrderNumber(),
                    TermsAccepted = true,
                    TermsAcceptedAt = DateTime.UtcNow,
                    TermsVersion = NormalizeTermsVersion(request.TermsVersion)
                };

                await _workspacePortalRepository.AddWorkspaceProposalAsync(proposal);
                await CreateHireTransactionsAsync(
                    requester,
                    jobPost.User,
                    jobPost.Title,
                    jobPost.Budget);

                activatedPurchase = true;
            }
            else if (!MarketplaceContentSupport.IsPurchasedProposalStatus(proposal.Status))
            {
                await EnsureWalletBalanceAsync(currentUserId, jobPost.Budget);

                proposal.ConversationId = conversation.Id;
                proposal.Title = jobPost.Title;
                proposal.Amount = jobPost.Budget;
                proposal.Currency = "USD";
                proposal.Status = "accepted";
                proposal.OrderNumber = string.IsNullOrWhiteSpace(proposal.OrderNumber) ? BuildOrderNumber() : proposal.OrderNumber;
                proposal.TermsAccepted = true;
                proposal.TermsAcceptedAt ??= DateTime.UtcNow;
                proposal.TermsVersion = NormalizeTermsVersion(request.TermsVersion);
                _workspacePortalRepository.UpdateWorkspaceProposal(proposal);

                await CreateHireTransactionsAsync(
                    requester,
                    jobPost.User,
                    jobPost.Title,
                    jobPost.Budget);

                activatedPurchase = true;
            }
            else if (proposal.ConversationId != conversation.Id)
            {
                proposal.ConversationId = conversation.Id;
                _workspacePortalRepository.UpdateWorkspaceProposal(proposal);
            }

            if (activatedPurchase)
            {
                conversationMessage =
                    $"Salam {MarketplaceContentSupport.GetDisplayName(jobPost.User)}, \"{jobPost.Title}\" tapÅŸÄ±rÄ±ÄŸÄ± Ã¼Ã§Ã¼n sifariÅŸi tÉ™sdiqlÉ™dim. {MarketplaceContentSupport.FormatMoney(jobPost.Budget)} balansÄ±mdan tutuldu vÉ™ iÅŸÉ™ baÅŸlaya bilÉ™rik.";
                currentUserNotification = new WorkspaceNotification
                {
                    UserId = currentUserId,
                    Type = "payment",
                    Title = "TapÅŸÄ±rÄ±q sifariÅŸi yaradÄ±ldÄ±",
                    Message = $"\"{jobPost.Title}\" Ã¼Ã§Ã¼n {MarketplaceContentSupport.FormatMoney(jobPost.Budget)} balansÄ±nÄ±zdan Ã§Ä±xÄ±ldÄ± vÉ™ sifariÅŸiniz aktivlÉ™ÅŸdi."
                };
                ownerNotification = new WorkspaceNotification
                {
                    UserId = jobPost.UserId,
                    Type = "order",
                    Title = "TapÅŸÄ±rÄ±q sifariÅŸi aldÄ±nÄ±z",
                    Message = $"{MarketplaceContentSupport.GetDisplayName(requester)} sizin \"{jobPost.Title}\" tapÅŸÄ±rÄ±ÄŸÄ±nÄ±zÄ± sifariÅŸ etdi."
                };
                responseMessage = "SifariÅŸ yaradÄ±ldÄ± vÉ™ mÉ™blÉ™ÄŸ balansÄ±nÄ±zdan Ã§Ä±xÄ±ldÄ±.";
            }
            else if (createdNewConversation)
            {
                conversationMessage =
                    $"Salam {MarketplaceContentSupport.GetDisplayName(jobPost.User)}, bu tapÅŸÄ±rÄ±q Ã¼zrÉ™ aktiv sifariÅŸimiz Ã¼Ã§Ã¼n chat-i yenidÉ™n aÃ§dÄ±m.";
                currentUserNotification = new WorkspaceNotification
                {
                    UserId = currentUserId,
                    Type = "order",
                    Title = "Aktiv sifariÅŸ Ã¼Ã§Ã¼n chat aÃ§Ä±ldÄ±",
                    Message = $"\"{jobPost.Title}\" Ã¼zrÉ™ aktiv sifariÅŸiniz Ã¼Ã§Ã¼n mesajlaÅŸma yenidÉ™n aÃ§Ä±ldÄ±."
                };
                ownerNotification = new WorkspaceNotification
                {
                    UserId = jobPost.UserId,
                    Type = "order",
                    Title = "Aktiv sifariÅŸ Ã¼Ã§Ã¼n yeni chat",
                    Message = $"{MarketplaceContentSupport.GetDisplayName(requester)} \"{jobPost.Title}\" Ã¼zrÉ™ chat-i yenidÉ™n aÃ§dÄ±."
                };
                responseMessage = "SifariÅŸ artÄ±q aktiv idi, chat yenidÉ™n aÃ§Ä±ldÄ±.";
            }
            else
            {
                responseMessage = "Bu xidmÉ™t artÄ±q sifariÅŸlÉ™rinizdÉ™ aktivdir.";
            }
        }
        else if (createdNewConversation)
        {
            conversationMessage = $"Hello {MarketplaceContentSupport.GetDisplayName(jobPost.User)}, I want to discuss your brief \"{jobPost.Title}\".";
            currentUserNotification = new WorkspaceNotification
            {
                UserId = currentUserId,
                Type = "general",
                Title = "Conversation opened",
                Message = $"Chat for \"{jobPost.Title}\" is now open."
            };
            ownerNotification = new WorkspaceNotification
            {
                UserId = jobPost.UserId,
                Type = "general",
                Title = "New conversation",
                Message = $"{MarketplaceContentSupport.GetDisplayName(requester)} opened a chat about \"{jobPost.Title}\"."
            };
            responseMessage = "Chat aÃ§Ä±ldÄ±.";
        }
        else
        {
            responseMessage = "Bu tapÅŸÄ±rÄ±q Ã¼Ã§Ã¼n chat artÄ±q aÃ§Ä±qdÄ±r.";
        }

        if (!string.IsNullOrWhiteSpace(conversationMessage))
        {
            await _conversationRepository.AddMessageAsync(new ConversationMessage
            {
                ConversationId = conversation.Id,
                SenderUserId = currentUserId,
                Text = conversationMessage
            });
        }

        if (currentUserNotification is not null)
        {
            await _workspacePortalRepository.AddWorkspaceNotificationAsync(currentUserNotification);
        }

        if (ownerNotification is not null)
        {
            await _workspacePortalRepository.AddWorkspaceNotificationAsync(ownerNotification);
        }

        await _unitOfWork.CommitAsync();

        if (shouldCreateProposal && proposal is not null)
        {
            documentStatus = await TryGenerateOrderDocumentAsync(proposal.Id, currentUserId);
        }

        if (createdNewConversation || activatedPurchase)
        {
            await _workspaceRealtimeNotifier.NotifyConversationUpdatedAsync(
                conversation.Id,
                new[] { currentUserId, jobPost.UserId });

            await _workspaceNotificationRealtimeNotifier.NotifyNotificationsChangedAsync(currentUserId);
            await _workspaceNotificationRealtimeNotifier.NotifyNotificationsChangedAsync(jobPost.UserId);
        }

        return new StartTaskConversationResponseDto
        {
            ConversationId = conversation.Id,
            ProposalId = proposal?.Id ?? Guid.Empty,
            CreatedNewConversation = createdNewConversation,
            Status = shouldCreateProposal
                ? proposal?.Status ?? "accepted"
                : "chat",
            Message = responseMessage,
            OrderNumber = proposal?.OrderNumber ?? string.Empty,
            DocumentStatus = string.IsNullOrWhiteSpace(documentStatus)
                ? proposal?.Documents.FirstOrDefault(item => !item.IsDeleted)?.Status ?? string.Empty
                : documentStatus
        };
    }

    private async Task EnsureWalletBalanceAsync(string userId, decimal requiredAmount)
    {
        var transactions = await _workspacePortalRepository.GetWalletTransactionsByUserIdAsync(userId);
        var availableBalance = MarketplaceContentSupport.CalculateAvailableWalletBalance(transactions);

        if (availableBalance < requiredAmount)
        {
            throw new InvalidOperationException("Your wallet balance is not enough for this hire.");
        }
    }

    private async Task CreateHireTransactionsAsync(AppUser requester, AppUser owner, string itemTitle, decimal amount)
    {
        await _workspacePortalRepository.AddWalletTransactionAsync(new WalletTransaction
        {
            UserId = requester.Id,
            Type = "fee",
            Title = $"Service order payment: {itemTitle}",
            Amount = amount,
            Currency = "USD",
            Status = "completed",
            Method = "Wallet balance",
            Reference = $"ORDPAY-{Guid.NewGuid():N}"[..15],
            Provider = "wallet"
        });

        await _workspacePortalRepository.AddWalletTransactionAsync(new WalletTransaction
        {
            UserId = owner.Id,
            Type = "income",
            Title = $"New order income: {itemTitle}",
            Amount = amount,
            Currency = "USD",
            Status = "pending",
            Method = $"Awaiting delivery confirmation from {MarketplaceContentSupport.GetDisplayName(requester)}",
            Reference = $"ORDINC-{Guid.NewGuid():N}"[..15],
            Provider = "wallet"
        });
    }

    private async Task<string> TryGenerateOrderDocumentAsync(Guid proposalId, string initiatedByUserId)
    {
        try
        {
            var document = await _workspaceOrderDocumentService.GenerateOrderDocumentAsync(proposalId, initiatedByUserId);
            return document.Status;
        }
        catch
        {
            return "failed";
        }
    }

    private static void EnsureTermsAccepted(StartTaskConversationRequestDto request)
    {
        if (!request.TermsAccepted)
        {
            throw new InvalidOperationException("Terms acceptance is required before placing an order.");
        }

        if (!string.Equals(NormalizeTermsVersion(request.TermsVersion), OrderTermsCatalog.CurrentVersion, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Terms version is not current.");
        }
    }

    private static string NormalizeTermsVersion(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? OrderTermsCatalog.CurrentVersion : value.Trim();
    }

    private static string BuildOrderNumber()
    {
        var datePart = DateTime.UtcNow.ToString("yyyyMMdd");
        var suffix = Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
        return $"ORD-{datePart}-{suffix}";
    }
}
