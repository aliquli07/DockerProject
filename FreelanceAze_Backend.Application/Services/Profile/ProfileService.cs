using FreelanceAze_Backend.Application.Common.Constants;
using FreelanceAze_Backend.Application.Common.Subscription;
using FreelanceAze_Backend.Application.Common.ReferenceData;
using FreelanceAze_Backend.Application.DTOs.Profile;
using FreelanceAze_Backend.Application.Interfaces.Infrastructure;
using FreelanceAze_Backend.Application.Interfaces.Repositories;
using FreelanceAze_Backend.Application.Interfaces.Services.Profile;
using FreelanceAze_Backend.Domain.Entities;
using FreelanceAze_Backend.Domain.Enums;

namespace FreelanceAze_Backend.Application.Services.Profile;

public class ProfileService : IProfileService
{
    private readonly IConversationRepository _conversationRepository;
    private readonly IProfileRepository _profileRepository;
    private readonly ISavedTalentRepository _savedTalentRepository;
    private readonly IWorkspacePortalRepository _workspacePortalRepository;
    private readonly IWorkspaceNotificationRealtimeNotifier _workspaceNotificationRealtimeNotifier;
    private readonly IUnitOfWork _unitOfWork;

    public ProfileService(
        IProfileRepository profileRepository,
        IWorkspacePortalRepository workspacePortalRepository,
        ISavedTalentRepository savedTalentRepository,
        IConversationRepository conversationRepository,
        IUnitOfWork unitOfWork,
        IWorkspaceNotificationRealtimeNotifier workspaceNotificationRealtimeNotifier)
    {
        _profileRepository = profileRepository;
        _workspacePortalRepository = workspacePortalRepository;
        _savedTalentRepository = savedTalentRepository;
        _conversationRepository = conversationRepository;
        _unitOfWork = unitOfWork;
        _workspaceNotificationRealtimeNotifier = workspaceNotificationRealtimeNotifier;
    }

    public async Task<CurrentUserProfileDto> GetCurrentUserProfileAsync(string userId)
    {
        var user = await _profileRepository.GetByIdAsync(userId);
        if (user is null)
            throw new KeyNotFoundException("User not found.");

        var roles = await _profileRepository.GetRoleNamesAsync(userId);
        return MapProfile(user, roles);
    }

    public async Task<CurrentUserProfileDto> UpdateCurrentUserProfileAsync(string userId, UpdateCurrentUserProfileRequestDto request)
    {
        var user = await _profileRepository.GetForUpdateAsync(userId);
        if (user is null)
            throw new KeyNotFoundException("User not found.");

        var hadTalentProfile = user.TalentProfile is not null;
        ApplyProfileUpdates(user, request);

        if (!hadTalentProfile && user.TalentProfile is not null)
        {
            _profileRepository.AddTalentProfile(user.TalentProfile);
        }

        await _unitOfWork.CommitAsync();

        var roles = await _profileRepository.GetRoleNamesAsync(userId);
        return MapProfile(user, roles, request.HourlyRate, request.Availability);
    }

    public async Task<ProfileSummaryDto> GetSummaryAsync(string userId)
    {
        var user = await _profileRepository.GetByIdAsync(userId);
        if (user is null)
            throw new KeyNotFoundException("User not found.");

        var nowUtc = DateTime.UtcNow;
        var jobs = await _workspacePortalRepository.GetJobPostsByUserIdAsync(userId);
        var savedItems = await _savedTalentRepository.GetSavedTalentProfilesByUserIdAsync(userId);
        var walletTransactions = await _workspacePortalRepository.GetWalletTransactionsByUserIdAsync(userId);
        var reviews = await _workspacePortalRepository.GetWorkspaceReviewsByUserIdAsync(userId);
        var conversations = await _conversationRepository.GetByUserIdAsync(userId);

        var rating = reviews.Count == 0
            ? user.TalentProfile?.Rating ?? 0
            : (decimal)reviews.Average(review => review.Rating);

        var availableBalance = walletTransactions
            .Where(transaction => transaction.Status.Equals("completed", StringComparison.OrdinalIgnoreCase))
            .Sum(transaction => transaction.Type.Equals("withdrawal", StringComparison.OrdinalIgnoreCase) || transaction.Type.Equals("fee", StringComparison.OrdinalIgnoreCase)
                ? -transaction.Amount
                : transaction.Amount);

        var monthlyEarnings = walletTransactions
            .Where(transaction =>
                transaction.Type.Equals("income", StringComparison.OrdinalIgnoreCase) &&
                transaction.Status.Equals("completed", StringComparison.OrdinalIgnoreCase) &&
                transaction.CreatedAt.Month == DateTime.UtcNow.Month &&
                transaction.CreatedAt.Year == DateTime.UtcNow.Year)
            .Sum(transaction => transaction.Amount);

        var totalEarnings = walletTransactions
            .Where(transaction =>
                transaction.Type.Equals("income", StringComparison.OrdinalIgnoreCase) &&
                transaction.Status.Equals("completed", StringComparison.OrdinalIgnoreCase))
            .Sum(transaction => transaction.Amount);

        var unreadMessages = conversations.Sum(conversation => GetUnreadConversationCount(conversation, userId));

        return new ProfileSummaryDto
        {
            MonthlyEarnings = FormatMoney(monthlyEarnings),
            TasksCompleted = jobs.Count(job => job.Status == JobStatus.Closed),
            ResponseRate = user.Status == UserStatus.Active ? "100%" : "0%",
            Rating = rating.ToString("0.0"),
            ReviewsCount = reviews.Count,
            Earnings = FormatMoney(totalEarnings),
            AvailableBalance = FormatMoney(Math.Max(availableBalance, 0)),
            ActiveTasks = jobs.Count(job => IsActiveVisibleListing(job, nowUtc)),
            PendingRequests = jobs.Count(job => job.Status == JobStatus.Pending),
            SavedItems = savedItems.Count,
            UnreadMessages = unreadMessages,
            CompletionRate = jobs.Count == 0 ? "0%" : $"{Math.Round((decimal)jobs.Count(job => job.Status == JobStatus.Closed) / jobs.Count * 100m, 0)}%",
            ResponseTime = unreadMessages > 0 ? "Active" : "Under 24h"
        };
    }

    public async Task<List<ProfileTaskItemDto>> GetTasksAsync(string userId)
    {
        var nowUtc = DateTime.UtcNow;
        var jobs = await _workspacePortalRepository.GetJobPostsByUserIdAsync(userId);

        return jobs
            .OrderByDescending(job => job.UpdatedAt ?? job.CreatedAt)
            .Select(job => new ProfileTaskItemDto
            {
                Id = job.Id,
                Title = job.Title,
                Status = MapListingStatus(job, nowUtc),
                Budget = FormatMoney(job.Budget)
            })
            .ToList();
    }

    public async Task<List<ProfileListingItemDto>> GetListingsAsync(string userId)
    {
        var nowUtc = DateTime.UtcNow;
        var jobs = await _workspacePortalRepository.GetJobPostsByUserIdAsync(userId);

        return jobs
            .OrderByDescending(job => job.UpdatedAt ?? job.CreatedAt)
            .Select(job => MapListing(job, nowUtc))
            .ToList();
    }

    public async Task<ProfileListingItemDto> UpdateListingStatusAsync(string userId, Guid listingId, string status)
    {
        var job = await _workspacePortalRepository.GetJobPostByIdForUserAsync(listingId, userId);
        if (job is null)
            throw new KeyNotFoundException("Listing was not found.");

        var nowUtc = DateTime.UtcNow;
        var normalizedStatus = Normalize(status)?.ToLowerInvariant() ?? "draft";
        if (normalizedStatus == "active")
        {
            var user = await _profileRepository.GetForUpdateAsync(userId);
            if (user is null)
                throw new KeyNotFoundException("User not found.");

            if (user.VerificationStatus != UserVerificationStatus.Verified)
                throw new InvalidOperationException("You must be verified before posting a job.");

            var policy = SubscriptionPolicyCatalog.GetPolicy(user.SubscriptionPlan);
            var alreadyActiveVisible = IsActiveVisibleListing(job, nowUtc);

            if (!alreadyActiveVisible && policy.MaxActivePublishedJobs.HasValue)
            {
                var activeVisibleJobs = await _workspacePortalRepository.CountActiveVisibleJobPostsByUserAsync(userId, nowUtc);
                if (activeVisibleJobs >= policy.MaxActivePublishedJobs.Value)
                {
                    throw new InvalidOperationException(
                        $"{policy.Name} plan allows up to {policy.MaxActivePublishedJobs.Value} active job posts. Upgrade your plan to publish more.");
                }
            }

            ApplyListingExpiration(job, policy, nowUtc);
        }

        ApplyListingStatus(job, status);
        _workspacePortalRepository.UpdateJobPost(job);
        await _unitOfWork.CommitAsync();

        return MapListing(job, nowUtc);
    }

    public async Task<List<ProfileProposalItemDto>> GetProposalsAsync(string userId)
    {
        var proposals = await _workspacePortalRepository.GetWorkspaceProposalsByUserIdAsync(userId);

        return proposals
            .OrderByDescending(proposal => proposal.CreatedAt)
            .Select(proposal => new ProfileProposalItemDto
            {
                Id = proposal.Id,
                JobTitle = proposal.Title,
                Status = Normalize(proposal.Status)?.ToLowerInvariant() ?? "pending",
                Amount = FormatMoney(proposal.Amount),
                SubmittedAt = FormatDate(proposal.CreatedAt),
                ClientName = ResolveProposalClientName(proposal)
            })
            .ToList();
    }

    public async Task<ProfileProposalItemDto> UpdateProposalStatusAsync(string userId, Guid proposalId, string status)
    {
        var proposal = await _workspacePortalRepository.GetWorkspaceProposalByIdAsync(proposalId, userId);
        if (proposal is null)
            throw new KeyNotFoundException("Proposal was not found.");

        proposal.Status = NormalizeProposalStatus(status);
        _workspacePortalRepository.UpdateWorkspaceProposal(proposal);
        await _unitOfWork.CommitAsync();

        return new ProfileProposalItemDto
        {
            Id = proposal.Id,
            JobTitle = proposal.Title,
            Status = proposal.Status,
            Amount = FormatMoney(proposal.Amount),
            SubmittedAt = FormatDate(proposal.CreatedAt),
            ClientName = ResolveProposalClientName(proposal)
        };
    }

    public async Task<List<ProfileReviewItemDto>> GetReviewsAsync(string userId)
    {
        var reviews = await _workspacePortalRepository.GetWorkspaceReviewsByUserIdAsync(userId);

        return reviews
            .OrderByDescending(review => review.CreatedAt)
            .Select(review => new ProfileReviewItemDto
            {
                Id = review.Id,
                Author = review.Author,
                Project = review.Project,
                Role = review.Role,
                Rating = review.Rating,
                Status = review.Status,
                Comment = review.Comment,
                CreatedAt = FormatDate(review.CreatedAt),
                TimeAgo = FormatDate(review.CreatedAt)
            })
            .ToList();
    }

    public async Task<List<ProfileSavedItemDto>> GetSavedItemsAsync(string userId)
    {
        var savedItems = await _savedTalentRepository.GetSavedTalentProfilesByUserIdAsync(userId);

        return savedItems
            .Select(savedItem => new ProfileSavedItemDto
            {
                Id = savedItem.Id,
                Title = string.IsNullOrWhiteSpace(savedItem.TalentProfile.Title)
                    ? GetDisplayName(savedItem.TalentProfile.User)
                    : $"{GetDisplayName(savedItem.TalentProfile.User)} - {savedItem.TalentProfile.Title}",
                Type = "Client profile",
                Meta = string.IsNullOrWhiteSpace(savedItem.TalentProfile.User.Country)
                    ? savedItem.TalentProfile.MainSkill
                    : $"{savedItem.TalentProfile.MainSkill} • {savedItem.TalentProfile.User.Country}"
            })
            .ToList();
    }

    public async Task RemoveSavedItemAsync(string userId, Guid savedItemId)
    {
        var savedItem = await _savedTalentRepository.GetSavedTalentProfileByIdAsync(savedItemId, userId);
        if (savedItem is null)
            throw new KeyNotFoundException("Saved item was not found.");

        _savedTalentRepository.RemoveSavedTalentProfile(savedItem);
        await _unitOfWork.CommitAsync();
    }

    public async Task<List<ProfileNotificationItemDto>> GetNotificationsAsync(string userId)
    {
        var notifications = await _workspacePortalRepository.GetWorkspaceNotificationsByUserIdAsync(userId);

        return notifications
            .OrderByDescending(notification => notification.CreatedAt)
            .Select(notification => new ProfileNotificationItemDto
            {
                Id = notification.Id,
                Title = notification.Title,
                Message = notification.Message,
                IsRead = notification.IsRead
            })
            .ToList();
    }

    public async Task<ProfileNotificationItemDto> MarkNotificationReadAsync(string userId, Guid notificationId)
    {
        var notification = await _workspacePortalRepository.GetWorkspaceNotificationByIdAsync(notificationId, userId);
        if (notification is null)
            throw new KeyNotFoundException("Notification was not found.");

        notification.IsRead = true;
        _workspacePortalRepository.UpdateWorkspaceNotification(notification);
        await _unitOfWork.CommitAsync();
        await _workspaceNotificationRealtimeNotifier.NotifyNotificationsChangedAsync(userId);

        return new ProfileNotificationItemDto
        {
            Id = notification.Id,
            Title = notification.Title,
            Message = notification.Message,
            IsRead = true
        };
    }

    public async Task<List<ProfileMessageItemDto>> GetMessagesAsync(string userId)
    {
        var conversations = await _conversationRepository.GetByUserIdAsync(userId);

        return conversations
            .Select(conversation =>
            {
                var lastMessage = conversation.Messages
                    .Where(message => !message.IsDeleted)
                    .OrderByDescending(message => message.CreatedAt)
                    .FirstOrDefault();

                var otherUser = conversation.UserOneId == userId ? conversation.UserTwo : conversation.UserOne;

                return new ProfileMessageItemDto
                {
                    Id = conversation.Id,
                    Sender = GetDisplayName(otherUser),
                    Text = lastMessage?.Text ?? "No messages yet.",
                    IsRead = GetUnreadConversationCount(conversation, userId) == 0,
                    TimeAgo = FormatDate(lastMessage?.CreatedAt ?? conversation.CreatedAt)
                };
            })
            .OrderByDescending(item => item.TimeAgo)
            .ToList();
    }

    public async Task<ProfileMessageItemDto> MarkMessageReadAsync(string userId, Guid messageId)
    {
        var conversation = await _conversationRepository.GetForUpdateAsync(messageId, userId);
        if (conversation is null)
            throw new KeyNotFoundException("Message thread was not found.");

        if (conversation.UserOneId == userId)
        {
            conversation.UserOneLastReadAt = DateTime.UtcNow;
        }
        else
        {
            conversation.UserTwoLastReadAt = DateTime.UtcNow;
        }

        _conversationRepository.Update(conversation);
        await _unitOfWork.CommitAsync();

        var otherUser = conversation.UserOneId == userId ? conversation.UserTwo : conversation.UserOne;
        var lastMessage = conversation.Messages
            .Where(message => !message.IsDeleted)
            .OrderByDescending(message => message.CreatedAt)
            .FirstOrDefault();

        return new ProfileMessageItemDto
        {
            Id = conversation.Id,
            Sender = GetDisplayName(otherUser),
            Text = lastMessage?.Text ?? "No messages yet.",
            IsRead = true,
            TimeAgo = FormatDate(lastMessage?.CreatedAt ?? conversation.CreatedAt)
        };
    }

    private static void ApplyProfileUpdates(AppUser user, UpdateCurrentUserProfileRequestDto request)
    {
        var normalizedFullName = Normalize(request.FullName);
        if (normalizedFullName is not null)
        {
            var (firstName, surname) = SplitName(normalizedFullName);
            user.Name = firstName;
            user.Surname = surname;
        }

        var normalizedActivityStatus = NormalizeActivityStatus(request.ActivityStatus, request.Availability);

        var country = Normalize(request.Country) ?? Normalize(request.Location);

        user.Country = country;
        user.PhoneNumber = CountryPhoneCatalog.NormalizePhoneNumber(country, request.PhoneNumber);
        user.Bio = Normalize(request.Bio);
        user.AvatarUrl = Normalize(request.AvatarUrl);

        var hasTalentInput =
            !string.IsNullOrWhiteSpace(request.Profession) ||
            !string.IsNullOrWhiteSpace(request.Headline) ||
            request.Skills is { Count: > 0 } ||
            !string.IsNullOrWhiteSpace(request.Bio) ||
            !string.IsNullOrWhiteSpace(request.AvatarUrl) ||
            !string.IsNullOrWhiteSpace(request.BannerUrl) ||
            normalizedActivityStatus is not null;

        if (hasTalentInput && user.TalentProfile is null)
        {
            user.TalentProfile = new TalentProfile
            {
                UserId = user.Id,
                Title = FirstNonEmpty(request.Profession, request.Headline, RoleConstants.Client)!,
                MainSkill = NormalizeSkills(request.Skills).FirstOrDefault() ?? "General",
                Bio = Normalize(request.Bio),
                ImageUrl = Normalize(request.AvatarUrl),
                BannerUrl = Normalize(request.BannerUrl),
                Status = ResolveTalentStatus(normalizedActivityStatus)
            };
        }

        if (user.TalentProfile is not null)
        {
            user.TalentProfile.Title = FirstNonEmpty(
                request.Profession,
                request.Headline,
                user.TalentProfile.Title,
                RoleConstants.Client)!;

            user.TalentProfile.MainSkill = FirstNonEmpty(
                NormalizeSkills(request.Skills).FirstOrDefault(),
                user.TalentProfile.MainSkill,
                "General")!;

            user.TalentProfile.Bio = Normalize(request.Bio);
            user.TalentProfile.ImageUrl = Normalize(request.AvatarUrl);
            user.TalentProfile.BannerUrl = Normalize(request.BannerUrl);

            if (normalizedActivityStatus is not null)
            {
                user.TalentProfile.Status = ResolveTalentStatus(normalizedActivityStatus);
            }
        }

        user.UpdatedAt = DateTime.UtcNow;
    }

    private static CurrentUserProfileDto MapProfile(
        AppUser user,
        List<string> roles,
        string? hourlyRateOverride = null,
        string? availabilityOverride = null)
    {
        var fullName = $"{user.Name} {user.Surname}".Trim();
        var primaryRole = RoleConstants.NormalizePrimaryRole(roles);
        var title = FirstNonEmpty(user.TalentProfile?.Title, primaryRole, RoleConstants.Client)!;
        var skills = NormalizeSkills(user.TalentProfile?.MainSkill);

        return new CurrentUserProfileDto
        {
            Id = user.Id,
            FirstName = FirstNonEmpty(user.Name, fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault(), "User")!,
            FullName = FirstNonEmpty(fullName, user.UserName, user.Email, "Account")!,
            Email = user.Email ?? string.Empty,
            Profession = title,
            Headline = title,
            Country = user.Country ?? string.Empty,
            Location = FirstNonEmpty(user.Country, "Location not specified")!,
            PhoneNumber = user.PhoneNumber ?? string.Empty,
            MemberSince = user.CreatedAt.ToString("yyyy"),
            Badge = ResolveBadge(user, roles),
            Bio = FirstNonEmpty(user.Bio, user.TalentProfile?.Bio, string.Empty)!,
            Availability = FirstNonEmpty(availabilityOverride, ResolveAvailability(user), "Available")!,
            ActivityStatus = ResolveActivityStatus(user),
            HourlyRate = Normalize(hourlyRateOverride) ?? string.Empty,
            AvatarInitials = BuildInitials(fullName),
            AvatarUrl = FirstNonEmpty(user.AvatarUrl, user.TalentProfile?.ImageUrl, string.Empty)!,
            BannerUrl = FirstNonEmpty(user.TalentProfile?.BannerUrl, string.Empty)!,
            CompletionRate = user.Status == UserStatus.Active ? 100 : 0,
            ResponseTime = "N/A",
            IsVerified = user.VerificationStatus == UserVerificationStatus.Verified,
            CanPostJobs = user.VerificationStatus == UserVerificationStatus.Verified,
            VerificationStatus = user.VerificationStatus.ToString(),
            VerificationNote = user.VerificationNote,
            Skills = skills
        };
    }

    private static ProfileListingItemDto MapListing(JobPost job, DateTime nowUtc)
    {
        return new ProfileListingItemDto
        {
            Id = job.Id,
            Title = job.Title,
            Status = MapListingStatus(job, nowUtc),
            Category = job.Category?.Name ?? "General",
            Budget = FormatMoney(job.Budget),
            UpdatedAt = FormatDate(job.UpdatedAt ?? job.CreatedAt)
        };
    }

    private static string MapListingStatus(JobPost job, DateTime nowUtc)
    {
        if (job.Status == JobStatus.Active &&
            job.Visibility == JobVisibility.Visible &&
            job.ExpiresAt.HasValue &&
            job.ExpiresAt <= nowUtc)
        {
            return "expired";
        }

        return job switch
        {
            { Status: JobStatus.Active, Visibility: JobVisibility.Visible } => "active",
            { Status: JobStatus.Active, Visibility: JobVisibility.Hidden } => "paused",
            { Status: JobStatus.Pending } => "draft",
            { Status: JobStatus.Closed } => "completed",
            _ => "draft"
        };
    }

    private static void ApplyListingStatus(JobPost job, string? status)
    {
        var normalizedStatus = Normalize(status)?.ToLowerInvariant() ?? "draft";

        switch (normalizedStatus)
        {
            case "active":
                job.Status = JobStatus.Active;
                job.Visibility = JobVisibility.Visible;
                break;
            case "paused":
                job.Status = JobStatus.Active;
                job.Visibility = JobVisibility.Hidden;
                break;
            case "completed":
                job.Status = JobStatus.Closed;
                job.Visibility = JobVisibility.Hidden;
                break;
            default:
                job.Status = JobStatus.Pending;
                job.Visibility = JobVisibility.Hidden;
                break;
        }
    }

    private static void ApplyListingExpiration(JobPost job, SubscriptionPolicy policy, DateTime nowUtc)
    {
        if (!policy.JobDurationDays.HasValue)
        {
            job.ExpiresAt = null;
            return;
        }

        if (!job.ExpiresAt.HasValue || job.ExpiresAt <= nowUtc)
        {
            job.ExpiresAt = nowUtc.AddDays(policy.JobDurationDays.Value);
        }
    }

    private static bool IsActiveVisibleListing(JobPost job, DateTime nowUtc)
    {
        return job.Status == JobStatus.Active &&
               job.Visibility == JobVisibility.Visible &&
               (!job.ExpiresAt.HasValue || job.ExpiresAt > nowUtc);
    }

    private static string ResolveBadge(AppUser user, IEnumerable<string> roles)
    {
        if (roles.Any(role => role.Equals(RoleConstants.Admin, StringComparison.OrdinalIgnoreCase)))
            return "Platform Admin";

        if (user.VerificationStatus == UserVerificationStatus.Verified)
            return "Verified Client";

        if (user.VerificationStatus == UserVerificationStatus.Pending)
            return "Verification Pending";

        if (user.VerificationStatus == UserVerificationStatus.Rejected)
            return "Verification Rejected";

        return "Client";
    }

    private static string ResolveAvailability(AppUser user)
    {
        if (user.Status == UserStatus.Blocked)
            return "Blocked";

        if (user.Status == UserStatus.Pending)
            return "Pending";

        if (user.TalentProfile?.Status == TalentStatus.Inactive)
            return "Unavailable";

        if (user.VerificationStatus == UserVerificationStatus.Pending)
            return "Verification pending";

        return "Available";
    }

    private static string ResolveActivityStatus(AppUser user)
    {
        if (user.Status == UserStatus.Blocked || user.Status == UserStatus.Pending)
            return "inactive";

        return user.TalentProfile?.Status == TalentStatus.Inactive ? "inactive" : "active";
    }

    private static string? NormalizeActivityStatus(string? activityStatus, string? availability)
    {
        var normalizedStatus = Normalize(activityStatus)?.ToLowerInvariant();
        if (normalizedStatus is "active" or "inactive")
            return normalizedStatus;

        var normalizedAvailability = Normalize(availability)?.ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(normalizedAvailability))
            return null;

        if (normalizedAvailability.Contains("unavailable", StringComparison.OrdinalIgnoreCase) ||
            normalizedAvailability.Contains("offline", StringComparison.OrdinalIgnoreCase) ||
            normalizedAvailability.Contains("away", StringComparison.OrdinalIgnoreCase) ||
            normalizedAvailability.Contains("limited", StringComparison.OrdinalIgnoreCase) ||
            normalizedAvailability.Contains("pending", StringComparison.OrdinalIgnoreCase) ||
            normalizedAvailability.Contains("blocked", StringComparison.OrdinalIgnoreCase))
        {
            return "inactive";
        }

        return "active";
    }

    private static TalentStatus ResolveTalentStatus(string? normalizedActivityStatus)
    {
        return string.Equals(normalizedActivityStatus, "inactive", StringComparison.OrdinalIgnoreCase)
            ? TalentStatus.Inactive
            : TalentStatus.Active;
    }

    private static string NormalizeProposalStatus(string? status)
    {
        var normalized = Normalize(status)?.ToLowerInvariant();

        return normalized switch
        {
            "shortlisted" => "shortlisted",
            "accepted" => "accepted",
            "rejected" => "rejected",
            _ => "pending"
        };
    }

    private static int GetUnreadConversationCount(Conversation conversation, string currentUserId)
    {
        var lastReadAt = conversation.UserOneId == currentUserId
            ? conversation.UserOneLastReadAt
            : conversation.UserTwoLastReadAt;

        return conversation.Messages.Count(message =>
            !message.IsDeleted &&
            message.SenderUserId != currentUserId &&
            (!lastReadAt.HasValue || message.CreatedAt > lastReadAt.Value));
    }

    private static string GetDisplayName(AppUser user)
    {
        var fullName = $"{user.Name} {user.Surname}".Trim();
        return string.IsNullOrWhiteSpace(fullName) ? user.UserName ?? user.Email ?? "User" : fullName;
    }

    private static string ResolveProposalClientName(WorkspaceProposal proposal)
    {
        if (proposal.JobPost?.User is not null)
        {
            return GetDisplayName(proposal.JobPost.User);
        }

        if (proposal.TalentProfile?.User is not null)
        {
            return GetDisplayName(proposal.TalentProfile.User);
        }

        return "Client";
    }

    private static List<string> NormalizeSkills(IEnumerable<string>? skills)
    {
        return skills?
            .Select(Normalize)
            .Where(skill => !string.IsNullOrWhiteSpace(skill))
            .Select(skill => skill!)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList()
            ?? new List<string>();
    }

    private static List<string> NormalizeSkills(string? rawSkills)
    {
        return string.IsNullOrWhiteSpace(rawSkills)
            ? new List<string>()
            : rawSkills
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(skill => skill.Trim())
                .Where(skill => !string.IsNullOrWhiteSpace(skill))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
    }

    private static string BuildInitials(string fullName)
    {
        var parts = fullName
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Take(2)
            .Select(part => char.ToUpperInvariant(part[0]).ToString())
            .ToList();

        return parts.Count == 0 ? "AC" : string.Concat(parts);
    }

    private static (string FirstName, string Surname) SplitName(string fullName)
    {
        var parts = fullName
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .ToList();

        if (parts.Count == 0)
            return ("User", string.Empty);

        if (parts.Count == 1)
            return (parts[0], string.Empty);

        return (parts[0], string.Join(' ', parts.Skip(1)));
    }

    private static string? Normalize(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    private static string? FirstNonEmpty(params string?[] values)
    {
        return values.FirstOrDefault(value => !string.IsNullOrWhiteSpace(value))?.Trim();
    }

    private static string FormatMoney(decimal amount)
    {
        return $"${Math.Round(amount, 2):0.##}";
    }

    private static string FormatDate(DateTime value)
    {
        return value.ToLocalTime().ToString("yyyy-MM-dd HH:mm");
    }
}
