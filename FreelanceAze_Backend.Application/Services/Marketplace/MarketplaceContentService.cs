using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using FreelanceAze_Backend.Application.Common.Subscription;
using FreelanceAze_Backend.Application.DTOs.Marketplace;
using FreelanceAze_Backend.Application.Interfaces.Infrastructure;
using FreelanceAze_Backend.Application.Interfaces.Repositories;
using FreelanceAze_Backend.Application.Interfaces.Services.Marketplace;
using FreelanceAze_Backend.Domain.Entities;
using FreelanceAze_Backend.Domain.Enums;

namespace FreelanceAze_Backend.Application.Services.Marketplace;

public class MarketplaceContentService : IMarketplaceContentService
{
    private static readonly Regex NonAlphaNumericRegex = new("[^a-z0-9]+", RegexOptions.Compiled);

    private readonly IConversationRepository _conversationRepository;
    private readonly IMarketplacePortalRepository _marketplacePortalRepository;
    private readonly IWorkspaceNotificationRealtimeNotifier _workspaceNotificationRealtimeNotifier;
    private readonly IWorkspaceRealtimeNotifier _workspaceRealtimeNotifier;
    private readonly IUnitOfWork _unitOfWork;

    public MarketplaceContentService(
        IMarketplacePortalRepository marketplacePortalRepository,
        IConversationRepository conversationRepository,
        IWorkspaceRealtimeNotifier workspaceRealtimeNotifier,
        IWorkspaceNotificationRealtimeNotifier workspaceNotificationRealtimeNotifier,
        IUnitOfWork unitOfWork)
    {
        _conversationRepository = conversationRepository;
        _marketplacePortalRepository = marketplacePortalRepository;
        _workspaceNotificationRealtimeNotifier = workspaceNotificationRealtimeNotifier;
        _workspaceRealtimeNotifier = workspaceRealtimeNotifier;
        _unitOfWork = unitOfWork;
    }

    public async Task<List<string>> GetPopularCategoriesAsync()
    {
        var categories = await _marketplacePortalRepository.GetActiveCategoriesAsync();
        var profiles = await _marketplacePortalRepository.GetTalentProfilesAsync();

        var topCategoryNames = categories
            .Select(category => new
            {
                category.Name,
                Score = category.JobPosts.Count(job => job.Visibility == JobVisibility.Visible) +
                        profiles.Count(profile => string.Equals(profile.MainSkill, category.Name, StringComparison.OrdinalIgnoreCase))
            })
            .OrderByDescending(item => item.Score)
            .ThenBy(item => item.Name)
            .Take(6)
            .Select(item => item.Name)
            .ToList();

        if (topCategoryNames.Count == 0)
        {
            return
            [
                "Design",
                "Development",
                "Marketing",
                "Content",
                "Video",
                "Support"
            ];
        }

        return topCategoryNames;
    }

    public async Task<List<CategoryOverviewItemDto>> GetCategoryOverviewAsync()
    {
        var categories = await _marketplacePortalRepository.GetActiveCategoriesAsync();
        var profiles = await _marketplacePortalRepository.GetTalentProfilesAsync();

        return categories
            .Take(6)
            .Select(category =>
            {
                var relatedProfiles = profiles
                    .Where(profile =>
                        string.Equals(profile.MainSkill, category.Name, StringComparison.OrdinalIgnoreCase) ||
                        profile.Title.Contains(category.Name, StringComparison.OrdinalIgnoreCase))
                    .ToList();

                var averageRate = relatedProfiles.Any()
                    ? relatedProfiles.Average(profile => EstimateHourlyRate(profile, profile.User))
                    : 35m;

                return new CategoryOverviewItemDto
                {
                    Title = category.Name,
                    Description = $"{category.Name} istiqamətində verified member-lər, delivery və əməkdaşlıq axını bir yerdədir.",
                    Emoji = ResolveCategoryEmoji(category.Name),
                    ProjectCount = category.JobPosts.Count(job => job.Visibility == JobVisibility.Visible) + relatedProfiles.Count,
                    AverageRate = FormatMoney(averageRate) + "/hr",
                    Items =
                    [
                        $"{category.Name} strategy",
                        $"{category.Name} delivery",
                        "Verified collaboration",
                        "Fast onboarding"
                    ]
                };
            })
            .ToList();
    }

    public Task<List<MarketplaceTestimonialDto>> GetFeaturedTestimonialsAsync()
    {
        List<MarketplaceTestimonialDto> testimonials =
        [
            new()
            {
                Name = "Aylin Mammadova",
                Role = "Startup founder",
                Metric = "92% faster shortlisting",
                Quote = "Verified members and clear profiles made the project kickoff much smoother than our older process.",
                Quote2 = "We moved from request to active collaboration in a single day."
            },
            new()
            {
                Name = "Murad Karimov",
                Role = "Product lead",
                Metric = "3 delivery teams aligned",
                Quote = "The platform helped us keep scope, messaging and delivery updates in one cleaner workflow.",
                Quote2 = "Notifications and profile trust signals reduced a lot of back-and-forth."
            },
            new()
            {
                Name = "Nigar Aliyeva",
                Role = "Operations manager",
                Metric = "Consistent project visibility",
                Quote = "We now keep ongoing orders, chats and verification checks inside the same member journey.",
                Quote2 = "It feels more reliable for both internal teams and external collaborators."
            }
        ];

        return Task.FromResult(testimonials);
    }

    public async Task<List<string>> GetFeaturedMemberCategoriesAsync()
    {
        var categories = await _marketplacePortalRepository.GetActiveCategoriesAsync();
        var profiles = await _marketplacePortalRepository.GetTalentProfilesAsync();

        var result = new List<string> { "All" };

        result.AddRange(categories.Select(category => category.Name));
        result.AddRange(profiles.Select(profile => profile.MainSkill));

        return result
            .Where(value => !string.IsNullOrWhiteSpace(value))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(value => value.Equals("All", StringComparison.OrdinalIgnoreCase) ? string.Empty : value)
            .ToList();
    }

    public async Task<FeaturedMembersResponseDto> GetFeaturedMembersAsync(
        string? currentUserId,
        string? category,
        string? search,
        string? budget,
        string? sort,
        int page,
        int limit)
    {
        var profiles = await _marketplacePortalRepository.GetTalentProfilesAsync();
        var savedIds = string.IsNullOrWhiteSpace(currentUserId)
            ? new HashSet<Guid>()
            : (await _marketplacePortalRepository.GetSavedTalentProfilesByUserIdAsync(currentUserId))
                .Select(item => item.TalentProfileId)
                .ToHashSet();

        var items = profiles
            .Select(profile => MapFeaturedMember(profile, savedIds.Contains(profile.Id)))
            .ToList();

        if (!string.IsNullOrWhiteSpace(category) && !string.Equals(category, "all", StringComparison.OrdinalIgnoreCase))
        {
            items = items
                .Where(item =>
                    item.Title.Contains(category, StringComparison.OrdinalIgnoreCase) ||
                    item.Tools.Any(tool => tool.Contains(category, StringComparison.OrdinalIgnoreCase)))
                .ToList();
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var normalizedSearch = search.Trim();
            items = items
                .Where(item =>
                    item.Name.Contains(normalizedSearch, StringComparison.OrdinalIgnoreCase) ||
                    item.Title.Contains(normalizedSearch, StringComparison.OrdinalIgnoreCase) ||
                    item.Location.Contains(normalizedSearch, StringComparison.OrdinalIgnoreCase) ||
                    item.Tools.Any(tool => tool.Contains(normalizedSearch, StringComparison.OrdinalIgnoreCase)))
                .ToList();
        }

        items = ApplyBudgetFilter(items, budget);
        items = ApplySort(items, sort);

        var safeLimit = Math.Max(1, limit);
        var safePage = Math.Max(1, page);
        var pagedItems = items
            .Skip((safePage - 1) * safeLimit)
            .Take(safeLimit)
            .ToList();

        return new FeaturedMembersResponseDto
        {
            Items = pagedItems,
            Total = items.Count,
            Page = safePage,
            Limit = safeLimit
        };
    }

    public async Task<ExploreMembersResponseDto> GetExploreMembersAsync(
        string? search,
        string? seller,
        string? category,
        string? duration,
        decimal? minBudget,
        decimal? maxBudget,
        string? sort)
    {
        var users = await _marketplacePortalRepository.GetActiveUsersAsync();

        var allRows = users
            .Select(MapExploreMemberRow)
            .Where(item => item.Tasks.Count > 0)
            .ToList();

        var categories = allRows
            .SelectMany(item => item.Tasks)
            .Select(item => item.Category)
            .Where(item => !string.IsNullOrWhiteSpace(item))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(item => item)
            .ToList();

        var durations = allRows
            .SelectMany(item => item.Tasks)
            .Select(item => item.Timeline)
            .Where(item => !string.IsNullOrWhiteSpace(item))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(item => item)
            .ToList();

        var filteredRows = ApplyExploreFilters(
            allRows,
            search,
            seller,
            category,
            duration,
            minBudget,
            maxBudget,
            sort);

        return new ExploreMembersResponseDto
        {
            Items = filteredRows,
            TotalMembers = filteredRows.Count,
            TotalTasks = filteredRows.Sum(item => item.Tasks.Count),
            Categories = categories,
            Durations = durations
        };
    }

    public async Task<SavedTalentResponseDto> ToggleSavedTalentAsync(string userId, Guid talentProfileId, bool isSaved)
    {
        var talentProfile = await _marketplacePortalRepository.GetTalentProfileByIdAsync(talentProfileId);
        if (talentProfile is null)
            throw new KeyNotFoundException("Member profile was not found.");

        var existing = await _marketplacePortalRepository.GetSavedTalentProfileByUserAndTalentAsync(userId, talentProfileId);

        if (isSaved && existing is null)
        {
            await _marketplacePortalRepository.AddSavedTalentProfileAsync(new SavedTalentProfile
            {
                UserId = userId,
                TalentProfileId = talentProfileId
            });

            await _unitOfWork.CommitAsync();
        }
        else if (!isSaved && existing is not null)
        {
            _marketplacePortalRepository.RemoveSavedTalentProfile(existing);
            await _unitOfWork.CommitAsync();
        }

        return new SavedTalentResponseDto
        {
            Id = talentProfileId,
            IsSaved = isSaved
        };
    }

    public async Task<List<PricingPlanDto>> GetPricingPlansAsync(string? billingPeriod)
    {
        _ = SubscriptionPolicyCatalog.NormalizeBillingPeriod(billingPeriod);

        return SubscriptionPolicyCatalog.GetAll()
            .Select(policy => new PricingPlanDto
            {
                Name = policy.Name,
                Monthly = policy.MonthlyPrice,
                Yearly = policy.YearlyPrice,
                Description = BuildSubscriptionDescription(policy),
                Features = BuildSubscriptionFeatures(policy),
                Badge = policy.Plan == UserSubscriptionPlan.Starter ? "Popular" : null
            })
            .ToList();
    }

    private static string BuildSubscriptionDescription(SubscriptionPolicy policy)
    {
        return policy.Plan switch
        {
            UserSubscriptionPlan.Free => "One active job post with a 15-day active duration.",
            UserSubscriptionPlan.Starter => "Up to five active job posts with a 30-day renewal cycle.",
            UserSubscriptionPlan.Growth => "Unlimited active job posts with no renewal deadline.",
            _ => "Marketplace subscription plan."
        };
    }

    private static List<string> BuildSubscriptionFeatures(SubscriptionPolicy policy)
    {
        var features = policy.Plan switch
        {
            UserSubscriptionPlan.Free => new List<string>
            {
                "1 active job post",
                "15-day active duration"
            },
            UserSubscriptionPlan.Starter => new List<string>
            {
                "5 active job posts",
                "30-day renewal cycle"
            },
            _ => new List<string>
            {
                "Unlimited active job posts",
                "No renewal deadline"
            }
        };

        features.Add("Verified publishing flow");
        features.Add("Workspace messaging and notifications");

        return features;
    }

    public Task<List<BlogSummaryDto>> GetLatestBlogsAsync(int limit)
    {
        var blogs = new List<BlogSummaryDto>
        {
            new()
            {
                Category = "Workflow",
                Date = DateTime.UtcNow.AddDays(-2).ToString("yyyy-MM-dd"),
                ReadTime = "5 min read",
                Title = "How verified onboarding reduces project risk",
                Summary = "Trust signals, profile clarity and structured conversations create a cleaner start for both sides.",
                Icon = "WF"
            },
            new()
            {
                Category = "Hiring",
                Date = DateTime.UtcNow.AddDays(-5).ToString("yyyy-MM-dd"),
                ReadTime = "4 min read",
                Title = "What to include in a stronger project brief",
                Summary = "Scope, delivery rhythm and decision ownership are the three details that remove most confusion.",
                Icon = "HR"
            },
            new()
            {
                Category = "Operations",
                Date = DateTime.UtcNow.AddDays(-8).ToString("yyyy-MM-dd"),
                ReadTime = "6 min read",
                Title = "Keeping orders, messages and reviews connected",
                Summary = "A single member journey is easier to track when operational signals stay in one shared space.",
                Icon = "OP"
            }
        };

        return Task.FromResult(blogs.Take(Math.Max(1, limit)).ToList());
    }

    public async Task<List<LiveJobCardDto>> GetLiveJobsAsync(int limit)
    {
        var jobs = await _marketplacePortalRepository.GetVisibleJobPostsAsync(limit);

        return jobs.Select(job =>
        {
            var ownerName = GetDisplayName(job.User);
            var ownerRating = job.User.TalentProfile?.Rating ?? 0m;
            var ownerAvatar = FirstNonEmpty(
                job.User.AvatarUrl,
                job.User.TalentProfile?.ImageUrl,
                CreatePlaceholderImage(ownerName, "#ff6b00", "#ffffff"));
            var gallery = BuildJobGallery(
                job,
                FirstNonEmpty(job.CoverImageUrl, ownerAvatar, CreatePlaceholderImage(job.Title, "#0f172a", "#f8fafc")));

            return new LiveJobCardDto
            {
                Id = job.Id,
                Slug = BuildJobSlug(job),
                Title = job.Title,
                Category = job.Category?.Name ?? "General",
                Budget = FormatMoney(job.Budget),
                BudgetType = job.BudgetType == BudgetType.Hourly ? "Hourly" : "Fixed Price",
                Timeline = string.IsNullOrWhiteSpace(job.ProjectLength) ? "Flexible timeline" : job.ProjectLength!,
                Summary = BuildJobSummary(job.Description),
                PostedAt = FormatPostedAt(job.UpdatedAt ?? job.CreatedAt),
                OwnerName = ownerName,
                OwnerLocation = string.IsNullOrWhiteSpace(job.User.Country) ? "Remote" : job.User.Country!,
                OwnerAvatarUrl = ownerAvatar,
                OwnerRating = ownerRating,
                OwnerReviewCount = 0,
                CoverImageUrl = gallery.FirstOrDefault() ?? ownerAvatar,
                ImageCount = gallery.Count,
                OwnerVerified = job.User.VerificationStatus == UserVerificationStatus.Verified
            };
        }).ToList();
    }

    public async Task<TaskDetailDto> GetTaskDetailBySlugAsync(string slug)
    {
        if (string.IsNullOrWhiteSpace(slug))
            throw new KeyNotFoundException("Task detail was not found.");

        var normalizedSlug = slug.Trim();
        var jobPost = await TryGetVisibleJobPostBySlugAsync(normalizedSlug);

        if (jobPost is not null)
        {
            return MapJobTaskDetail(jobPost);
        }

        var profiles = await _marketplacePortalRepository.GetTalentProfilesAsync();
        var profile = profiles.FirstOrDefault(item => string.Equals(BuildProfileSlug(item), normalizedSlug, StringComparison.OrdinalIgnoreCase));

        if (profile is null)
            throw new KeyNotFoundException("Task detail was not found.");

        return MapProfileTaskDetail(profile);
    }

    public async Task<StartTaskConversationResponseDto> StartTaskConversationAsync(string currentUserId, string slug, StartTaskConversationRequestDto request)
    {
        var requester = await _marketplacePortalRepository.GetUserByIdAsync(currentUserId)
            ?? throw new KeyNotFoundException("User not found.");
        var normalizedRequest = request ?? new StartTaskConversationRequestDto();
        var action = NormalizeConversationAction(normalizedRequest.Action);

        if (string.IsNullOrWhiteSpace(slug))
            throw new KeyNotFoundException("Task detail was not found.");

        var normalizedSlug = slug.Trim();
        var jobPost = await TryGetVisibleJobPostBySlugAsync(normalizedSlug);

        if (jobPost is not null)
        {
            return await StartJobConversationAsync(requester, jobPost, action);
        }

        var profiles = await _marketplacePortalRepository.GetTalentProfilesAsync();
        var profile = profiles.FirstOrDefault(item => string.Equals(BuildProfileSlug(item), normalizedSlug, StringComparison.OrdinalIgnoreCase));

        if (profile is null)
            throw new KeyNotFoundException("Task detail was not found.");

        return await StartProfileConversationAsync(requester, profile, normalizedRequest, action);
    }

    private async Task<JobPost?> TryGetVisibleJobPostBySlugAsync(string slug)
    {
        if (!TryExtractGuidFromSlug(slug, out var jobPostId))
        {
            return null;
        }

        var jobPost = await _marketplacePortalRepository.GetVisibleJobPostByIdAsync(jobPostId);
        if (jobPost is null)
        {
            return null;
        }

        return string.Equals(BuildJobSlug(jobPost), slug, StringComparison.OrdinalIgnoreCase)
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

        var estimatedRate = EstimateHourlyRate(profile, profile.User);
        var selectedPackage = ResolveTaskPackage(estimatedRate, request.PackageKey);
        var conversation = await _conversationRepository.GetByParticipantPairAsync(currentUserId, profile.UserId);
        var createdNewConversation = conversation is null;

        if (conversation is null)
        {
            conversation = new Conversation
            {
                Title = $"{selectedPackage.Name} collaboration with {GetDisplayName(profile.User)}",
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
        string responseMessage;
        string? conversationMessage = null;
        WorkspaceNotification? currentUserNotification = null;
        WorkspaceNotification? ownerNotification = null;

        if (shouldCreateProposal)
        {
            proposal = await _marketplacePortalRepository.GetWorkspaceProposalByUserAndTalentAsync(currentUserId, profile.Id);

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
                    Status = "accepted"
                };

                await _marketplacePortalRepository.AddWorkspaceProposalAsync(proposal);
                await CreateHireTransactionsAsync(
                    requester,
                    profile.User,
                    proposal.Title,
                    selectedPackage.Price);

                activatedPurchase = true;
            }
            else if (!IsPurchasedProposalStatus(proposal.Status))
            {
                await EnsureWalletBalanceAsync(currentUserId, selectedPackage.Price);

                proposal.ConversationId = conversation.Id;
                proposal.Title = $"{selectedPackage.Name} collaboration - {profile.MainSkill}";
                proposal.Amount = selectedPackage.Price;
                proposal.Status = "accepted";
                _marketplacePortalRepository.UpdateWorkspaceProposal(proposal);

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
                _marketplacePortalRepository.UpdateWorkspaceProposal(proposal);
            }

            if (activatedPurchase)
            {
                conversationMessage =
                    $"Salam {GetDisplayName(profile.User)}, {selectedPackage.Name} xidməti üçün sifarişi təsdiqlədim. {FormatMoney(selectedPackage.Price)} məbləğ balansımdan tutuldu və əməkdaşlığa başlaya bilərik.";
                currentUserNotification = new WorkspaceNotification
                {
                    UserId = currentUserId,
                    Type = "payment",
                    Title = "Sifariş yaradıldı",
                    Message = $"{selectedPackage.Name} xidməti üçün {FormatMoney(selectedPackage.Price)} balansınızdan çıxıldı və sifarişiniz aktivləşdi."
                };
                ownerNotification = new WorkspaceNotification
                {
                    UserId = profile.UserId,
                    Type = "order",
                    Title = "Yeni sifariş qəbul edildi",
                    Message = $"{GetDisplayName(requester)} sizin {selectedPackage.Name} xidmətinizi sifariş etdi."
                };
                responseMessage = "Sifariş yaradıldı və məbləğ balansınızdan çıxıldı.";
            }
            else if (createdNewConversation)
            {
                conversationMessage =
                    $"Salam {GetDisplayName(profile.User)}, bu xidmət üzrə aktiv sifarişimiz üçün chat-i yenidən açdım.";
                currentUserNotification = new WorkspaceNotification
                {
                    UserId = currentUserId,
                    Type = "order",
                    Title = "Aktiv sifariş üçün chat açıldı",
                    Message = $"{GetDisplayName(profile.User)} ilə aktiv sifarişiniz üzrə mesajlaşma yenidən açıldı."
                };
                ownerNotification = new WorkspaceNotification
                {
                    UserId = profile.UserId,
                    Type = "order",
                    Title = "Aktiv sifariş üçün yeni chat",
                    Message = $"{GetDisplayName(requester)} aktiv sifarişiniz üzrə chat-i yenidən açdı."
                };
                responseMessage = "Sifariş artıq aktiv idi, chat yenidən açıldı.";
            }
            else
            {
                responseMessage = "Bu xidmət artıq sifarişlərinizdə aktivdir.";
            }
        }
        else if (createdNewConversation)
        {
            conversationMessage = $"Hello {GetDisplayName(profile.User)}, I would like to discuss your {profile.MainSkill} service.";
            currentUserNotification = new WorkspaceNotification
            {
                UserId = currentUserId,
                Type = "general",
                Title = "Conversation opened",
                Message = $"Chat with {GetDisplayName(profile.User)} is now open."
            };
            ownerNotification = new WorkspaceNotification
            {
                UserId = profile.UserId,
                Type = "general",
                Title = "New conversation",
                Message = $"{GetDisplayName(requester)} sent you a new chat request."
            };
            responseMessage = "Chat açıldı.";
        }
        else
        {
            responseMessage = "Bu istifadəçi ilə chat artıq açıqdır.";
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
            await _marketplacePortalRepository.AddWorkspaceNotificationAsync(currentUserNotification);
        }

        if (ownerNotification is not null)
        {
            await _marketplacePortalRepository.AddWorkspaceNotificationAsync(ownerNotification);
        }

        await _unitOfWork.CommitAsync();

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
            Message = responseMessage
        };
    }

    private async Task<StartTaskConversationResponseDto> StartJobConversationAsync(AppUser requester, JobPost jobPost, string action)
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
        string responseMessage;
        string? conversationMessage = null;
        WorkspaceNotification? currentUserNotification = null;
        WorkspaceNotification? ownerNotification = null;

        if (shouldCreateProposal)
        {
            proposal = await _marketplacePortalRepository.GetWorkspaceProposalByUserAndJobPostAsync(currentUserId, jobPost.Id);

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
                    Status = "accepted"
                };

                await _marketplacePortalRepository.AddWorkspaceProposalAsync(proposal);
                await CreateHireTransactionsAsync(
                    requester,
                    jobPost.User,
                    jobPost.Title,
                    jobPost.Budget);

                activatedPurchase = true;
            }
            else if (!IsPurchasedProposalStatus(proposal.Status))
            {
                await EnsureWalletBalanceAsync(currentUserId, jobPost.Budget);

                proposal.ConversationId = conversation.Id;
                proposal.Title = jobPost.Title;
                proposal.Amount = jobPost.Budget;
                proposal.Status = "accepted";
                _marketplacePortalRepository.UpdateWorkspaceProposal(proposal);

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
                _marketplacePortalRepository.UpdateWorkspaceProposal(proposal);
            }

            if (activatedPurchase)
            {
                conversationMessage =
                    $"Salam {GetDisplayName(jobPost.User)}, \"{jobPost.Title}\" tapşırığı üçün sifarişi təsdiqlədim. {FormatMoney(jobPost.Budget)} balansımdan tutuldu və işə başlaya bilərik.";
                currentUserNotification = new WorkspaceNotification
                {
                    UserId = currentUserId,
                    Type = "payment",
                    Title = "Tapşırıq sifarişi yaradıldı",
                    Message = $"\"{jobPost.Title}\" üçün {FormatMoney(jobPost.Budget)} balansınızdan çıxıldı və sifarişiniz aktivləşdi."
                };
                ownerNotification = new WorkspaceNotification
                {
                    UserId = jobPost.UserId,
                    Type = "order",
                    Title = "Tapşırıq sifarişi aldınız",
                    Message = $"{GetDisplayName(requester)} sizin \"{jobPost.Title}\" tapşırığınızı sifariş etdi."
                };
                responseMessage = "Sifariş yaradıldı və məbləğ balansınızdan çıxıldı.";
            }
            else if (createdNewConversation)
            {
                conversationMessage =
                    $"Salam {GetDisplayName(jobPost.User)}, bu tapşırıq üzrə aktiv sifarişimiz üçün chat-i yenidən açdım.";
                currentUserNotification = new WorkspaceNotification
                {
                    UserId = currentUserId,
                    Type = "order",
                    Title = "Aktiv sifariş üçün chat açıldı",
                    Message = $"\"{jobPost.Title}\" üzrə aktiv sifarişiniz üçün mesajlaşma yenidən açıldı."
                };
                ownerNotification = new WorkspaceNotification
                {
                    UserId = jobPost.UserId,
                    Type = "order",
                    Title = "Aktiv sifariş üçün yeni chat",
                    Message = $"{GetDisplayName(requester)} \"{jobPost.Title}\" üzrə chat-i yenidən açdı."
                };
                responseMessage = "Sifariş artıq aktiv idi, chat yenidən açıldı.";
            }
            else
            {
                responseMessage = "Bu xidmət artıq sifarişlərinizdə aktivdir.";
            }
        }
        else if (createdNewConversation)
        {
            conversationMessage = $"Hello {GetDisplayName(jobPost.User)}, I want to discuss your brief \"{jobPost.Title}\".";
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
                Message = $"{GetDisplayName(requester)} opened a chat about \"{jobPost.Title}\"."
            };
            responseMessage = "Chat açıldı.";
        }
        else
        {
            responseMessage = "Bu tapşırıq üçün chat artıq açıqdır.";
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
            await _marketplacePortalRepository.AddWorkspaceNotificationAsync(currentUserNotification);
        }

        if (ownerNotification is not null)
        {
            await _marketplacePortalRepository.AddWorkspaceNotificationAsync(ownerNotification);
        }

        await _unitOfWork.CommitAsync();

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
            Message = responseMessage
        };
    }

    private async Task EnsureWalletBalanceAsync(string userId, decimal requiredAmount)
    {
        var transactions = await _marketplacePortalRepository.GetWalletTransactionsByUserIdAsync(userId);
        var availableBalance = CalculateAvailableWalletBalance(transactions);

        if (availableBalance < requiredAmount)
        {
            throw new InvalidOperationException("Your wallet balance is not enough for this hire.");
        }
    }

    private async Task CreateHireTransactionsAsync(AppUser requester, AppUser owner, string itemTitle, decimal amount)
    {
        await _marketplacePortalRepository.AddWalletTransactionAsync(new WalletTransaction
        {
            UserId = requester.Id,
            Type = "fee",
            Title = $"Service order payment: {itemTitle}",
            Amount = amount,
            Status = "completed",
            Method = "Wallet balance"
        });

        await _marketplacePortalRepository.AddWalletTransactionAsync(new WalletTransaction
        {
            UserId = owner.Id,
            Type = "income",
            Title = $"New order income: {itemTitle}",
            Amount = amount,
            Status = "pending",
            Method = $"Awaiting delivery confirmation from {GetDisplayName(requester)}"
        });
    }

    private static decimal CalculateAvailableWalletBalance(IEnumerable<WalletTransaction> transactions)
    {
        return transactions
            .Where(transaction => string.Equals(transaction.Status, "completed", StringComparison.OrdinalIgnoreCase))
            .Sum(transaction => transaction.Type switch
            {
                "withdrawal" => -transaction.Amount,
                "fee" => -transaction.Amount,
                _ => transaction.Amount
            });
    }

    private static bool IsPurchasedProposalStatus(string? status)
    {
        var normalizedStatus = (status ?? string.Empty).Trim().ToLowerInvariant();

        return normalizedStatus is "accepted" or "active" or "in-progress" or "in_progress" or "completed";
    }

    private static string NormalizeConversationAction(string? action)
    {
        var normalizedAction = (action ?? "hire").Trim().ToLowerInvariant();
        return normalizedAction == "chat" ? "chat" : "hire";
    }

    private static TaskDetailDto MapProfileTaskDetail(TalentProfile profile)
    {
        var card = MapFeaturedMember(profile, false);
        var rate = card.HourlyRate == 0 ? 35 : card.HourlyRate;
        var mainImage = !string.IsNullOrWhiteSpace(card.Avatar)
            ? card.Avatar
            : CreatePlaceholderImage($"{card.Name} profile", "#ff6b00", "#101828");
        var ownerTasks = BuildOwnerTasksForProfile(profile, card, mainImage, rate);

        return new TaskDetailDto
        {
            Id = profile.Id,
            OwnerUserId = profile.UserId,
            Slug = BuildProfileSlug(profile),
            DetailType = "member-service",
            Title = $"{card.Title} support for your next project",
            Category = profile.MainSkill,
            Rating = Math.Max(4.2m, card.Rating),
            Reviews = Math.Max(3, card.Reviews),
            Sales = Math.Max(5, profile.User.JobPosts.Count),
            Views = Math.Max(48, profile.User.JobPosts.Count * 12),
            Summary = string.IsNullOrWhiteSpace(profile.Bio)
                ? $"{card.Name} verified member olaraq {profile.MainSkill} istiqamətində çevik və təmiz delivery təqdim edir."
                : profile.Bio!,
            Packages =
            [
                new TaskPackageDto
                {
                    Key = "starter",
                    Name = "Starter",
                    Price = Math.Round(rate * 2, 0),
                    Description = "Qısa scope və sürətli kickoff üçün giriş paketi.",
                    Delivery = "3 days",
                    Revisions = "1 revision"
                },
                new TaskPackageDto
                {
                    Key = "growth",
                    Name = "Growth",
                    Price = Math.Round(rate * 5, 0),
                    Description = "Əsas delivery mərhələləri və daha detallı əməkdaşlıq axını.",
                    Delivery = "7 days",
                    Revisions = "3 revisions"
                },
                new TaskPackageDto
                {
                    Key = "scale",
                    Name = "Scale",
                    Price = Math.Round(rate * 9, 0),
                    Description = "Daha geniş scope və çox addımlı koordinasiya üçün premium paket.",
                    Delivery = "14 days",
                    Revisions = "Unlimited revisions"
                }
            ],
            Gallery =
            [
                mainImage,
                CreatePlaceholderImage($"{profile.MainSkill} preview", "#0f766e", "#f8fafc"),
                CreatePlaceholderImage($"{card.Name} workflow", "#1d4ed8", "#f8fafc")
            ],
            Highlights =
            [
                "Verified member workflow",
                "Clear communication checkpoints",
                "Structured delivery milestones",
                "Reusable collaboration templates"
            ],
            Overview =
            [
                $"{card.Name} üçün əsas fokus daha təmiz briefing, çevik icra və stabil kommunikasiya ritmidir.",
                "Bu xidmət scope-un formalaşdırılması, prioritetlərin yığılması və delivery gözləntilərinin aydınlaşdırılması üçün uyğundur.",
                "İş axını sadə saxlanılır: kickoff, ara yoxlama və final təhvil addımları öncədən planlaşdırılır."
            ],
            Faqs =
            [
                new TaskFaqDto
                {
                    Question = "How does the collaboration start?",
                    Answer = "Scope və əsas gözləntilər təsdiqləndikdən sonra mesajlaşma və delivery planı ilə başlanır."
                },
                new TaskFaqDto
                {
                    Question = "Can the package be adjusted?",
                    Answer = "Bəli, paketlər kickoff mərhələsində layihənin ölçüsünə uyğun yığcam şəkildə yenilənə bilər."
                },
                new TaskFaqDto
                {
                    Question = "What makes this flow different?",
                    Answer = "Verified profil, birləşmiş messages və sadə order görünüşü əməkdaşlığı daha şəffaf edir."
                }
            ],
            Tags =
            [
                profile.MainSkill,
                "Verified member",
                "Delivery",
                "Collaboration"
            ],
            Included =
            [
                "Kickoff alignment",
                "Milestone updates",
                "Final handoff notes",
                "Structured communication"
            ],
            OwnerTasks = ownerTasks,
            Avatar = mainImage,
            Review = new TaskReviewSnippetDto
            {
                Author = "Platform member",
                Score = Math.Max(4.5m, profile.Rating == 0 ? 4.7m : profile.Rating),
                TimeAgo = "recently",
                Text = "Clear communication, predictable workflow and strong ownership throughout the delivery."
            },
            Name = card.Name,
            Role = card.Title,
            HourlyRate = rate.ToString("0", CultureInfo.InvariantCulture),
            Location = card.Location,
            Contact = new TaskContactDto
            {
                Email = profile.User.Email ?? "member@freelanceaze.az",
                Phone = profile.User.PhoneNumber ?? "+994 00 000 00 00"
            },
            Delivery = card.Duration,
            Tools = card.Tools,
            SellerStats = new TaskSellerStatsDto
            {
                Sales = Math.Max(5, profile.User.JobPosts.Count),
                RatingPercent = Math.Max(92, (int)Math.Round(Math.Min(5m, Math.Max(4.5m, profile.Rating == 0 ? 4.8m : profile.Rating)) / 5m * 100m)),
                DeliveryDays = card.Duration
            }
        };
    }

    private static TaskDetailDto MapJobTaskDetail(JobPost jobPost)
    {
        var owner = jobPost.User;
        var ownerName = GetDisplayName(owner);
        var ownerTitle = FirstNonEmpty(owner.TalentProfile?.Title, "Project owner");
        var ownerRating = owner.TalentProfile is { Rating: > 0 } talentProfile ? talentProfile.Rating : 4.6m;
        var ownerAvatar = FirstNonEmpty(owner.AvatarUrl, owner.TalentProfile?.ImageUrl, CreatePlaceholderImage(ownerName, "#ff6b00", "#ffffff"));
        var ownerTasks = BuildOwnerTasksForJob(jobPost, ownerAvatar);
        var ownerActiveBriefs = Math.Max(1, ownerTasks.Count);
        var ownerTotalBriefs = ownerActiveBriefs;
        var gallery = BuildJobGallery(
            jobPost,
            FirstNonEmpty(jobPost.CoverImageUrl, ownerAvatar, CreatePlaceholderImage(jobPost.Title, "#0f172a", "#f8fafc")));
        var coverImage = gallery.FirstOrDefault() ?? ownerAvatar;
        var budgetLabel = jobPost.BudgetType == BudgetType.Hourly ? "Hourly budget" : "Project budget";
        var delivery = string.IsNullOrWhiteSpace(jobPost.ProjectLength) ? "Flexible timeline" : jobPost.ProjectLength!;

        return new TaskDetailDto
        {
            Id = jobPost.Id,
            OwnerUserId = jobPost.UserId,
            Slug = BuildJobSlug(jobPost),
            DetailType = "job-brief",
            Title = jobPost.Title,
            Category = jobPost.Category?.Name ?? "General",
            Rating = Math.Max(4.2m, ownerRating),
            Reviews = Math.Max(1, ownerTotalBriefs),
            Sales = Math.Max(1, ownerActiveBriefs),
            Views = Math.Max(24, ownerTotalBriefs * 11),
            Summary = string.IsNullOrWhiteSpace(jobPost.Description)
                ? "This member shared a live brief and is ready to discuss scope, budget and delivery expectations."
                : jobPost.Description.Trim(),
            Packages =
            [
                new TaskPackageDto
                {
                    Key = "job-brief",
                    Name = budgetLabel,
                    Price = Math.Round(jobPost.Budget, 0),
                    Description = "Hire this task directly, lock the budget and start the delivery flow with one clean order.",
                    Delivery = delivery,
                    Revisions = "Scope can be refined in chat"
                }
            ],
            Gallery = gallery,
            Highlights = BuildJobHighlights(jobPost),
            Overview = BuildJobOverview(jobPost),
            Faqs = BuildJobFaqs(jobPost),
            Tags = BuildJobTags(jobPost),
            Included =
            [
                "Direct access to the job owner",
                "Budget and scope alignment",
                "Timeline clarification",
                "Order-ready brief"
            ],
            OwnerTasks = ownerTasks,
            Avatar = ownerAvatar,
            Review = new TaskReviewSnippetDto
            {
                Author = ownerName,
                Score = Math.Max(4.3m, ownerRating),
                TimeAgo = FormatPostedAt(jobPost.UpdatedAt ?? jobPost.CreatedAt),
                Text = BuildJobSummary(jobPost.Description)
            },
            Name = ownerName,
            Role = ownerTitle,
            HourlyRate = $"{FormatMoney(jobPost.Budget)} {jobPost.BudgetType switch
            {
                BudgetType.Hourly => "hourly",
                _ => "fixed"
            }}",
            Location = string.IsNullOrWhiteSpace(owner.Country) ? "Remote" : owner.Country!,
            Contact = new TaskContactDto
            {
                Email = "Shared after chat starts",
                Phone = "Protected"
            },
            Delivery = delivery,
            Tools = BuildJobTools(jobPost),
            SellerStats = new TaskSellerStatsDto
            {
                Sales = Math.Max(1, ownerActiveBriefs),
                RatingPercent = Math.Max(88, (int)Math.Round(Math.Min(5m, Math.Max(4.2m, ownerRating)) / 5m * 100m)),
                DeliveryDays = delivery
            },
            PrimaryActionLabel = "Hire me for this task",
            SecondaryActionLabel = "Browse more jobs",
            ShowComparePackages = false,
            ReviewSectionEyebrow = "Project snapshot",
            ReviewSectionTitle = "What this brief needs from the next collaborator",
            ReviewCardTitle = "Brief summary",
            OwnerCtaLabel = "Browse more jobs"
        };
    }

    private static List<TaskOwnerTaskDto> BuildOwnerTasksForProfile(
        TalentProfile profile,
        FeaturedMemberDto card,
        string mainImage,
        decimal rate)
    {
        var visibleJobs = GetVisibleOwnerJobs(profile.User);
        if (visibleJobs.Count == 0)
        {
            return
            [
                BuildProfileServiceTask(profile, card, mainImage, rate)
            ];
        }

        return visibleJobs
            .Select(job => MapOwnerTask(job, mainImage, false))
            .GroupBy(item => item.Slug, StringComparer.OrdinalIgnoreCase)
            .Select(group => group.First())
            .Take(6)
            .ToList();
    }

    private static List<TaskOwnerTaskDto> BuildOwnerTasksForJob(JobPost currentJob, string fallbackImage)
    {
        var visibleJobs = GetVisibleOwnerJobs(currentJob.User);
        var ownerTasks = new List<TaskOwnerTaskDto>
        {
            MapOwnerTask(currentJob, fallbackImage, true)
        };

        ownerTasks.AddRange(visibleJobs
            .Where(job => job.Id != currentJob.Id)
            .Select(job => MapOwnerTask(job, fallbackImage, false)));

        return ownerTasks
            .GroupBy(item => item.Slug, StringComparer.OrdinalIgnoreCase)
            .Select(group => group.First())
            .Take(6)
            .ToList();
    }

    private static TaskOwnerTaskDto BuildProfileServiceTask(
        TalentProfile profile,
        FeaturedMemberDto card,
        string mainImage,
        decimal rate)
    {
        return new TaskOwnerTaskDto
        {
            Id = profile.Id,
            Slug = BuildProfileSlug(profile),
            Title = $"{card.Title} support for your next project",
            Category = profile.MainSkill,
            BudgetLabel = $"From {FormatMoney(Math.Round(rate * 2, 0))}",
            Timeline = card.Duration,
            Summary = string.IsNullOrWhiteSpace(profile.Bio)
                ? $"{card.Name} is ready to align the brief, timeline and delivery flow around this service."
                : BuildJobSummary(profile.Bio),
            CoverImageUrl = mainImage,
            IsCurrent = true
        };
    }

    private static TaskOwnerTaskDto MapOwnerTask(JobPost jobPost, string fallbackImage, bool isCurrent)
    {
        var gallery = BuildJobGallery(jobPost, fallbackImage);

        return new TaskOwnerTaskDto
        {
            Id = jobPost.Id,
            Slug = BuildJobSlug(jobPost),
            Title = jobPost.Title,
            Category = jobPost.Category?.Name ?? "General",
            BudgetLabel = jobPost.BudgetType == BudgetType.Hourly
                ? $"{FormatMoney(jobPost.Budget)}/hr"
                : FormatMoney(jobPost.Budget),
            Timeline = string.IsNullOrWhiteSpace(jobPost.ProjectLength) ? "Flexible timeline" : jobPost.ProjectLength!,
            Summary = BuildJobSummary(jobPost.Description),
            CoverImageUrl = gallery.FirstOrDefault() ?? fallbackImage,
            IsCurrent = isCurrent
        };
    }

    private static List<JobPost> GetVisibleOwnerJobs(AppUser owner)
    {
        var nowUtc = DateTime.UtcNow;

        return owner.JobPosts
            .Where(job =>
                !job.IsDeleted &&
                job.Status == JobStatus.Active &&
                job.Visibility == JobVisibility.Visible &&
                (!job.ExpiresAt.HasValue || job.ExpiresAt > nowUtc))
            .OrderByDescending(job => job.UpdatedAt ?? job.CreatedAt)
            .ToList();
    }

    private static List<FeaturedMemberDto> ApplyBudgetFilter(List<FeaturedMemberDto> items, string? budget)
    {
        var normalizedBudget = (budget ?? "all").Trim().ToLowerInvariant();

        return normalizedBudget switch
        {
            "under-50" => items.Where(item => item.HourlyRate < 50).ToList(),
            "50-80" => items.Where(item => item.HourlyRate >= 50 && item.HourlyRate <= 80).ToList(),
            "80-plus" => items.Where(item => item.HourlyRate > 80).ToList(),
            _ => items
        };
    }

    private static List<ExploreMemberRowDto> ApplyExploreFilters(
        List<ExploreMemberRowDto> items,
        string? search,
        string? seller,
        string? category,
        string? duration,
        decimal? minBudget,
        decimal? maxBudget,
        string? sort)
    {
        var normalizedSearch = search?.Trim();
        var normalizedSeller = seller?.Trim();
        var normalizedCategory = category?.Trim();
        var normalizedDuration = duration?.Trim();

        var filtered = new List<ExploreMemberRowDto>();

        foreach (var item in items)
        {
            if (!string.IsNullOrWhiteSpace(normalizedSeller) &&
                !item.Name.Contains(normalizedSeller, StringComparison.OrdinalIgnoreCase) &&
                !item.Title.Contains(normalizedSeller, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var rowMatchesSearch = string.IsNullOrWhiteSpace(normalizedSearch) ||
                                   item.Name.Contains(normalizedSearch, StringComparison.OrdinalIgnoreCase) ||
                                   item.Title.Contains(normalizedSearch, StringComparison.OrdinalIgnoreCase) ||
                                   item.Country.Contains(normalizedSearch, StringComparison.OrdinalIgnoreCase) ||
                                   item.Skills.Any(skill => skill.Contains(normalizedSearch, StringComparison.OrdinalIgnoreCase));

            var tasks = item.Tasks
                .Where(task =>
                    (string.IsNullOrWhiteSpace(normalizedCategory) ||
                     string.Equals(normalizedCategory, "all", StringComparison.OrdinalIgnoreCase) ||
                     task.Category.Contains(normalizedCategory, StringComparison.OrdinalIgnoreCase)) &&
                    (string.IsNullOrWhiteSpace(normalizedDuration) ||
                     string.Equals(normalizedDuration, "all", StringComparison.OrdinalIgnoreCase) ||
                     task.Timeline.Contains(normalizedDuration, StringComparison.OrdinalIgnoreCase)) &&
                    (!minBudget.HasValue || task.BudgetAmount >= minBudget.Value) &&
                    (!maxBudget.HasValue || task.BudgetAmount <= maxBudget.Value) &&
                    (string.IsNullOrWhiteSpace(normalizedSearch) ||
                     rowMatchesSearch ||
                     task.Title.Contains(normalizedSearch, StringComparison.OrdinalIgnoreCase) ||
                     task.Summary.Contains(normalizedSearch, StringComparison.OrdinalIgnoreCase) ||
                     task.Category.Contains(normalizedSearch, StringComparison.OrdinalIgnoreCase)))
                .ToList();

            if (tasks.Count == 0)
            {
                continue;
            }

            filtered.Add(new ExploreMemberRowDto
            {
                UserId = item.UserId,
                TalentProfileId = item.TalentProfileId,
                ProfileSlug = item.ProfileSlug,
                ProfileActionLabel = item.ProfileActionLabel,
                Name = item.Name,
                Title = item.Title,
                AvatarUrl = item.AvatarUrl,
                BannerUrl = item.BannerUrl,
                Country = item.Country,
                Badge = item.Badge,
                Availability = item.Availability,
                Bio = item.Bio,
                Rating = item.Rating,
                Reviews = item.Reviews,
                CompletedProjects = item.CompletedProjects,
                TaskCount = tasks.Count,
                Skills = item.Skills,
                Tasks = tasks
            });
        }

        var normalizedSort = (sort ?? "recent").Trim().ToLowerInvariant();

        return normalizedSort switch
        {
            "rating" => filtered
                .OrderByDescending(item => item.Rating)
                .ThenByDescending(item => item.TaskCount)
                .ToList(),
            "budget-high" => filtered
                .OrderByDescending(item => item.Tasks.Max(task => task.BudgetAmount))
                .ThenByDescending(item => item.TaskCount)
                .ToList(),
            "budget-low" => filtered
                .OrderBy(item => item.Tasks.Min(task => task.BudgetAmount))
                .ThenByDescending(item => item.Rating)
                .ToList(),
            "tasks" => filtered
                .OrderByDescending(item => item.TaskCount)
                .ThenByDescending(item => item.Rating)
                .ToList(),
            "name" => filtered
                .OrderBy(item => item.Name)
                .ToList(),
            _ => filtered
        };
    }

    private static List<FeaturedMemberDto> ApplySort(List<FeaturedMemberDto> items, string? sort)
    {
        var normalizedSort = (sort ?? "rating").Trim().ToLowerInvariant();

        return normalizedSort switch
        {
            "reviews" => items.OrderByDescending(item => item.Reviews).ToList(),
            "price-low" => items.OrderBy(item => item.HourlyRate).ToList(),
            "price-high" => items.OrderByDescending(item => item.HourlyRate).ToList(),
            _ => items.OrderByDescending(item => item.Rating).ThenByDescending(item => item.Reviews).ToList()
        };
    }

    private static FeaturedMemberDto MapFeaturedMember(TalentProfile profile, bool isSaved)
    {
        var user = profile.User;
        var displayName = GetDisplayName(user);
        var relatedJobs = user.JobPosts.Where(job => !job.IsDeleted).ToList();
        var hourlyRate = EstimateHourlyRate(profile, user);

        return new FeaturedMemberDto
        {
            Id = profile.Id,
            Name = displayName,
            Title = string.IsNullOrWhiteSpace(profile.Title) ? "Verified Member" : profile.Title,
            Avatar = FirstNonEmpty(user.AvatarUrl, profile.ImageUrl, CreatePlaceholderImage(displayName, "#ff6b00", "#ffffff")),
            Banner = FirstNonEmpty(profile.BannerUrl, string.Empty),
            Rating = profile.Rating == 0 ? 4.6m : Math.Round(profile.Rating, 1),
            Reviews = Math.Max(2, relatedJobs.Count + 2),
            HourlyRate = hourlyRate,
            Duration = ResolveDuration(relatedJobs),
            Location = string.IsNullOrWhiteSpace(user.Country) ? "Remote" : user.Country!,
            Tools = BuildTools(profile),
            Featured = profile.IsFeatured,
            Badge = ResolveBadge(user),
            Availability = ResolveAvailability(profile, user),
            CompletedProjects = Math.Max(relatedJobs.Count, profile.IsFeatured ? 6 : 2),
            IsSaved = isSaved
        };
    }

    private static ExploreMemberRowDto MapExploreMemberRow(AppUser user)
    {
        var profile = user.TalentProfile;
        var displayName = GetDisplayName(user);
        var nowUtc = DateTime.UtcNow;
        var visibleJobs = user.JobPosts
            .Where(job =>
                !job.IsDeleted &&
                job.Status == JobStatus.Active &&
                job.Visibility == JobVisibility.Visible &&
                (!job.ExpiresAt.HasValue || job.ExpiresAt > nowUtc))
            .OrderByDescending(job => job.UpdatedAt ?? job.CreatedAt)
            .ToList();
        var avatarUrl = FirstNonEmpty(
            user.AvatarUrl,
            profile?.ImageUrl,
            CreatePlaceholderImage(displayName, "#ff6b00", "#ffffff"));
        var bannerUrl = FirstNonEmpty(profile?.BannerUrl, string.Empty);
        var title = FirstNonEmpty(profile?.Title, user.Bio, "Verified marketplace member");
        var skills = new List<string>();

        if (!string.IsNullOrWhiteSpace(profile?.MainSkill))
        {
            skills.Add(profile.MainSkill);
        }

        skills.AddRange(visibleJobs
            .Select(job => job.Category?.Name)
            .Where(name => !string.IsNullOrWhiteSpace(name))
            .Cast<string>());

        return new ExploreMemberRowDto
        {
            UserId = user.Id,
            TalentProfileId = profile?.Id,
            ProfileSlug = profile is not null ? BuildProfileSlug(profile) : string.Empty,
            ProfileActionLabel = profile is not null ? "Open profile" : "Browse tasks",
            Name = displayName,
            Title = title,
            AvatarUrl = avatarUrl,
            BannerUrl = bannerUrl,
            Country = string.IsNullOrWhiteSpace(user.Country) ? "Remote" : user.Country!,
            Badge = ResolveBadge(user),
            Availability = ResolveAvailability(profile, user),
            Bio = FirstNonEmpty(profile?.Bio, user.Bio, "This member is actively publishing tasks and collaborating through FreelanceAze."),
            Rating = profile?.Rating is > 0 ? Math.Round(profile.Rating, 1) : (user.VerificationStatus == UserVerificationStatus.Verified ? 4.8m : 4.4m),
            Reviews = Math.Max(visibleJobs.Count * 2, user.VerificationStatus == UserVerificationStatus.Verified ? 4 : 1),
            CompletedProjects = Math.Max(visibleJobs.Count, profile?.IsFeatured == true ? 8 : 2),
            TaskCount = visibleJobs.Count,
            Skills = skills
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Take(4)
                .ToList(),
            Tasks = visibleJobs.Select(job => MapExploreTask(job, user, avatarUrl)).ToList()
        };
    }

    private static ExploreMemberTaskCardDto MapExploreTask(JobPost jobPost, AppUser owner, string fallbackImage)
    {
        var gallery = BuildJobGallery(jobPost, fallbackImage);

        return new ExploreMemberTaskCardDto
        {
            Id = jobPost.Id,
            Slug = BuildJobSlug(jobPost),
            Title = jobPost.Title,
            Category = jobPost.Category?.Name ?? "General",
            BudgetAmount = jobPost.Budget,
            BudgetLabel = FormatMoney(jobPost.Budget),
            BudgetType = GetBudgetTypeLabel(jobPost.BudgetType),
            Timeline = string.IsNullOrWhiteSpace(jobPost.ProjectLength) ? "Flexible timeline" : jobPost.ProjectLength!,
            Summary = BuildJobSummary(jobPost.Description),
            CoverImageUrl = gallery.FirstOrDefault() ?? fallbackImage,
            PostedAt = FormatPostedAt(jobPost.UpdatedAt ?? jobPost.CreatedAt),
            IsVerifiedOwner = owner.VerificationStatus == UserVerificationStatus.Verified
        };
    }

    private static decimal EstimateHourlyRate(TalentProfile profile, AppUser user)
    {
        var baseRate = profile.IsFeatured ? 65m : 35m;
        var ratingBonus = Math.Round((profile.Rating == 0 ? 4.5m : profile.Rating) * 4, 0);
        var verificationBonus = user.VerificationStatus == UserVerificationStatus.Verified ? 10m : 0m;

        return baseRate + ratingBonus + verificationBonus;
    }

    private static List<string> BuildTools(TalentProfile profile)
    {
        var values = new List<string>();

        if (!string.IsNullOrWhiteSpace(profile.MainSkill))
        {
            values.Add(profile.MainSkill);
        }

        if (!string.IsNullOrWhiteSpace(profile.Title))
        {
            values.AddRange(profile.Title.Split(' ', StringSplitOptions.RemoveEmptyEntries).Take(2));
        }

        values.Add("Delivery");
        values.Add("Communication");

        return values
            .Select(value => value.Trim())
            .Where(value => !string.IsNullOrWhiteSpace(value))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(4)
            .ToList();
    }

    private static string ResolveBadge(AppUser user)
    {
        return user.VerificationStatus == UserVerificationStatus.Verified
            ? "Verified Member"
            : "Active Member";
    }

    private static string ResolveAvailability(TalentProfile? profile, AppUser user)
    {
        if (user.Status == UserStatus.Blocked)
            return "Unavailable";

        if (profile?.Status == TalentStatus.Inactive)
            return "Limited availability";

        if (user.VerificationStatus == UserVerificationStatus.Pending)
            return "Verification pending";

        return "Available now";
    }

    private static string ResolveDuration(List<JobPost> relatedJobs)
    {
        return relatedJobs.Count switch
        {
            >= 8 => "3 Days",
            >= 4 => "5 Days",
            _ => "7 Days"
        };
    }

    private static TaskPackageDto ResolveTaskPackage(decimal rate, string? packageKey)
    {
        var packages = new[]
        {
            new TaskPackageDto
            {
                Key = "starter",
                Name = "Starter",
                Price = Math.Round(rate * 2, 0),
                Description = "Quick kickoff package",
                Delivery = "3 days",
                Revisions = "1 revision"
            },
            new TaskPackageDto
            {
                Key = "growth",
                Name = "Growth",
                Price = Math.Round(rate * 5, 0),
                Description = "Balanced collaboration package",
                Delivery = "7 days",
                Revisions = "3 revisions"
            },
            new TaskPackageDto
            {
                Key = "scale",
                Name = "Scale",
                Price = Math.Round(rate * 9, 0),
                Description = "Expanded multi-step package",
                Delivery = "14 days",
                Revisions = "Unlimited revisions"
            }
        };

        if (string.IsNullOrWhiteSpace(packageKey))
            return packages[1];

        return packages.FirstOrDefault(item => item.Key.Equals(packageKey.Trim(), StringComparison.OrdinalIgnoreCase))
            ?? packages[1];
    }

    private static string ResolveCategoryEmoji(string categoryName)
    {
        var normalized = categoryName.Trim().ToLowerInvariant();

        return normalized switch
        {
            var value when value.Contains("design") => "DS",
            var value when value.Contains("video") => "VD",
            var value when value.Contains("market") => "MK",
            var value when value.Contains("content") => "CT",
            var value when value.Contains("react") || value.Contains("develop") || value.Contains("code") => "DV",
            _ => "WR"
        };
    }

    private static string GetDisplayName(AppUser user)
    {
        var fullName = $"{user.Name} {user.Surname}".Trim();
        return string.IsNullOrWhiteSpace(fullName) ? user.UserName ?? user.Email ?? "Member" : fullName;
    }

    private static string BuildProfileSlug(TalentProfile profile)
    {
        var display = $"{GetDisplayName(profile.User)}-{profile.Title}";
        var normalized = RemoveDiacritics(display).ToLowerInvariant().Trim();
        normalized = normalized.Replace("&", " and ");
        normalized = NonAlphaNumericRegex.Replace(normalized, "-");
        return normalized.Trim('-');
    }

    private static string RemoveDiacritics(string value)
    {
        var normalized = value.Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder();

        foreach (var character in normalized)
        {
            var category = CharUnicodeInfo.GetUnicodeCategory(character);
            if (category != UnicodeCategory.NonSpacingMark)
            {
                builder.Append(character);
            }
        }

        return builder.ToString().Normalize(NormalizationForm.FormC);
    }

    private static string CreatePlaceholderImage(string label, string background, string foreground)
    {
        var safeLabel = string.IsNullOrWhiteSpace(label) ? "Profile" : label;
        var svg =
            $"<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 800 520'>" +
            $"<rect width='800' height='520' rx='36' fill='{background}' />" +
            $"<text x='50%' y='50%' dominant-baseline='middle' text-anchor='middle' fill='{foreground}' font-size='42' font-family='Arial'>{System.Security.SecurityElement.Escape(safeLabel)}</text>" +
            "</svg>";

        return $"data:image/svg+xml;charset=UTF-8,{Uri.EscapeDataString(svg)}";
    }

    private static string FormatMoney(decimal value)
    {
        return $"${Math.Round(value, 0):0}";
    }

    private static List<string> BuildJobHighlights(JobPost jobPost)
    {
        var highlights = new List<string>
        {
            $"Budget: {FormatMoney(jobPost.Budget)} {GetBudgetTypeLabel(jobPost.BudgetType)}",
            $"Timeline: {FirstNonEmpty(jobPost.ProjectLength, "Flexible delivery window")}",
            $"Category: {FirstNonEmpty(jobPost.Category?.Name, "General")}",
            jobPost.User.VerificationStatus == UserVerificationStatus.Verified
                ? "Verified job owner"
                : "Active job owner"
        };

        return highlights
            .Where(item => !string.IsNullOrWhiteSpace(item))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private static List<string> BuildJobOverview(JobPost jobPost)
    {
        var description = string.IsNullOrWhiteSpace(jobPost.Description)
            ? "The owner is ready to discuss deliverables, timing and the best way to approach the brief."
            : jobPost.Description.Trim();

        return
        [
            description,
            $"{GetDisplayName(jobPost.User)} is looking for a collaborator in {FirstNonEmpty(jobPost.Category?.Name, "this area")} with a {GetBudgetTypeLabel(jobPost.BudgetType)} budget of {FormatMoney(jobPost.Budget)}.",
            $"The initial timeline is {FirstNonEmpty(jobPost.ProjectLength, "flexible")}. Hire this task to lock the budget, then align milestones, scope and delivery details in chat."
        ];
    }

    private static List<TaskFaqDto> BuildJobFaqs(JobPost jobPost)
    {
        return
        [
            new()
            {
                Question = "How do I express interest in this brief?",
                Answer = "Use the conversation action to reach the job owner directly and continue the discussion inside workspace messages."
            },
            new()
            {
                Question = "Can the scope or budget be refined?",
                Answer = $"Yes. The current budget is shared as a {GetBudgetTypeLabel(jobPost.BudgetType)} starting point and the final scope can be aligned in chat."
            },
            new()
            {
                Question = "What happens after the first message?",
                Answer = "A dedicated conversation opens for both sides, notifications are sent instantly and the brief stays linked to that discussion."
            }
        ];
    }

    private static List<string> BuildJobTags(JobPost jobPost)
    {
        return new[]
            {
                jobPost.Category?.Name,
                GetBudgetTypeLabel(jobPost.BudgetType),
                FirstNonEmpty(jobPost.ProjectLength, "Flexible"),
                jobPost.User.VerificationStatus == UserVerificationStatus.Verified ? "Verified owner" : "Active owner"
            }
            .Where(item => !string.IsNullOrWhiteSpace(item))
            .Select(item => item!)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private static List<string> BuildJobTools(JobPost jobPost)
    {
        return new[]
            {
                jobPost.Category?.Name,
                GetBudgetTypeLabel(jobPost.BudgetType),
                "Job brief",
                "Direct chat"
            }
            .Where(item => !string.IsNullOrWhiteSpace(item))
            .Select(item => item!)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(4)
            .ToList();
    }

    private static List<string> BuildJobGallery(JobPost jobPost, string fallbackImage)
    {
        var gallery = jobPost.MediaItems
            .Where(item =>
                !item.IsDeleted &&
                item.FileType == MediaType.Image &&
                !string.IsNullOrWhiteSpace(item.FileUrl))
            .OrderByDescending(item => item.IsPrimary)
            .ThenBy(item => item.SortOrder)
            .Select(item => item.FileUrl.Trim())
            .ToList();

        if (!string.IsNullOrWhiteSpace(jobPost.CoverImageUrl))
        {
            gallery.Insert(0, jobPost.CoverImageUrl.Trim());
        }

        if (gallery.Count == 0 && !string.IsNullOrWhiteSpace(fallbackImage))
        {
            gallery.Add(fallbackImage);
        }

        return gallery
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(6)
            .ToList();
    }

    private static string BuildJobSlug(JobPost jobPost)
    {
        var normalizedTitle = RemoveDiacritics(jobPost.Title).ToLowerInvariant().Trim();
        normalizedTitle = normalizedTitle.Replace("&", " and ");
        normalizedTitle = NonAlphaNumericRegex.Replace(normalizedTitle, "-").Trim('-');

        if (string.IsNullOrWhiteSpace(normalizedTitle))
        {
            normalizedTitle = "job-brief";
        }

        return $"{normalizedTitle}-{jobPost.Id:N}";
    }

    private static bool TryExtractGuidFromSlug(string slug, out Guid id)
    {
        id = Guid.Empty;

        if (string.IsNullOrWhiteSpace(slug))
        {
            return false;
        }

        var candidate = slug
            .Split('-', StringSplitOptions.RemoveEmptyEntries)
            .LastOrDefault();

        if (string.IsNullOrWhiteSpace(candidate))
        {
            return false;
        }

        return Guid.TryParseExact(candidate, "N", out id) || Guid.TryParse(candidate, out id);
    }

    private static string GetBudgetTypeLabel(BudgetType budgetType)
    {
        return budgetType == BudgetType.Hourly ? "Hourly" : "Fixed Price";
    }

    private static string BuildJobSummary(string? description)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            return "Clear scope, budget and delivery checkpoints are ready for collaboration.";
        }

        var trimmed = description.Trim();
        return trimmed.Length > 150 ? $"{trimmed[..150]}..." : trimmed;
    }

    private static string FormatPostedAt(DateTime value)
    {
        var elapsed = DateTime.UtcNow - value;

        if (elapsed.TotalHours < 1)
        {
            return "Posted moments ago";
        }

        if (elapsed.TotalDays < 1)
        {
            return $"Posted {Math.Max(1, (int)elapsed.TotalHours)}h ago";
        }

        if (elapsed.TotalDays < 7)
        {
            return $"Posted {Math.Max(1, (int)elapsed.TotalDays)}d ago";
        }

        return $"Posted {value.ToLocalTime():dd MMM}";
    }

    private static string FirstNonEmpty(params string?[] values)
    {
        return values.FirstOrDefault(value => !string.IsNullOrWhiteSpace(value)) ?? string.Empty;
    }
}
