using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using FreelanceAze_Backend.Application.DTOs.Workspace;
using FreelanceAze_Backend.Application.Interfaces.Infrastructure;
using FreelanceAze_Backend.Application.Interfaces.Repositories;
using FreelanceAze_Backend.Application.Interfaces.Services.Workspace;
using FreelanceAze_Backend.Domain.Entities;
using FreelanceAze_Backend.Domain.Enums;

namespace FreelanceAze_Backend.Application.Services.Workspace;

public class WorkspacePortalService : IWorkspacePortalService
{
    private static readonly Regex NonAlphaNumericRegex = new("[^a-z0-9]+", RegexOptions.Compiled);

    private readonly IUserCredentialService _userCredentialService;
    private readonly IWorkspacePortalRepository _workspacePortalRepository;
    private readonly IWorkspaceNotificationRealtimeNotifier _workspaceNotificationRealtimeNotifier;
    private readonly IUnitOfWork _unitOfWork;

    public WorkspacePortalService(
        IWorkspacePortalRepository workspacePortalRepository,
        IUnitOfWork unitOfWork,
        IUserCredentialService userCredentialService,
        IWorkspaceNotificationRealtimeNotifier workspaceNotificationRealtimeNotifier)
    {
        _workspacePortalRepository = workspacePortalRepository;
        _unitOfWork = unitOfWork;
        _userCredentialService = userCredentialService;
        _workspaceNotificationRealtimeNotifier = workspaceNotificationRealtimeNotifier;
    }

    public async Task<WorkspaceOrdersResponseDto> GetOrdersAsync(string userId, string? search, string? status, string? role, string? sort)
    {
        var jobs = await _workspacePortalRepository.GetJobPostsByUserIdAsync(userId);
        var proposals = await _workspacePortalRepository.GetWorkspaceProposalsByUserIdAsync(userId);

        var items = jobs
            .Select(MapOwnerOrder)
            .Concat(proposals.Select(MapParticipantOrder))
            .ToList();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var normalizedSearch = search.Trim().ToLowerInvariant();
            items = items
                .Where(item =>
                    item.Title.ToLowerInvariant().Contains(normalizedSearch) ||
                    item.Category.ToLowerInvariant().Contains(normalizedSearch) ||
                    item.LastUpdate.ToLowerInvariant().Contains(normalizedSearch))
                .ToList();
        }

        var normalizedStatus = NormalizeFilter(status);
        if (normalizedStatus != "all")
        {
            items = items.Where(item => item.Status == normalizedStatus).ToList();
        }

        var normalizedRole = NormalizeFilter(role);
        if (normalizedRole != "all")
        {
            items = items.Where(item => item.Role == normalizedRole).ToList();
        }

        items = ApplyOrderSort(items, sort);

        return new WorkspaceOrdersResponseDto
        {
            Items = items,
            Summary = new WorkspaceOrderSummaryDto
            {
                Active = items.Count(item => item.Status == "active"),
                Review = items.Count(item => item.Status == "review"),
                Completed = items.Count(item => item.Status == "completed"),
                TotalValue = FormatMoney(jobs.Sum(job => job.Budget) + proposals.Sum(proposal => proposal.Amount))
            }
        };
    }

    public async Task<WorkspaceNotificationsResponseDto> GetNotificationsAsync(string userId, string? search, string? type, string? state)
    {
        var notifications = await EnsureNotificationsAsync(userId);
        var items = notifications.Select(MapNotification).ToList();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var normalizedSearch = search.Trim().ToLowerInvariant();
            items = items
                .Where(item =>
                    item.Title.ToLowerInvariant().Contains(normalizedSearch) ||
                    item.Message.ToLowerInvariant().Contains(normalizedSearch))
                .ToList();
        }

        var normalizedType = NormalizeFilter(type);
        if (normalizedType != "all")
        {
            items = items.Where(item => item.Type == normalizedType).ToList();
        }

        var normalizedState = NormalizeFilter(state);
        if (normalizedState == "unread")
        {
            items = items.Where(item => !item.IsRead).ToList();
        }

        return new WorkspaceNotificationsResponseDto
        {
            Items = items,
            Summary = new WorkspaceNotificationSummaryDto
            {
                Unread = items.Count(item => !item.IsRead),
                Payments = items.Count(item => item.Type == "payment"),
                Security = items.Count(item => item.Type == "security")
            }
        };
    }

    public async Task<WorkspaceNotificationDto> MarkNotificationReadAsync(string userId, Guid notificationId)
    {
        var notification = await _workspacePortalRepository.GetWorkspaceNotificationByIdAsync(notificationId, userId);
        if (notification is null)
            throw new KeyNotFoundException("Notification was not found.");

        notification.IsRead = true;
        _workspacePortalRepository.UpdateWorkspaceNotification(notification);
        await _unitOfWork.CommitAsync();
        await _workspaceNotificationRealtimeNotifier.NotifyNotificationsChangedAsync(userId);

        return MapNotification(notification);
    }

    public async Task MarkAllNotificationsReadAsync(string userId)
    {
        var notifications = await _workspacePortalRepository.GetWorkspaceNotificationsByUserIdAsync(userId);
        var hasUnreadNotifications = notifications.Any(item => !item.IsRead);

        foreach (var notification in notifications.Where(item => !item.IsRead))
        {
            var trackedNotification = await _workspacePortalRepository.GetWorkspaceNotificationByIdAsync(notification.Id, userId);
            if (trackedNotification is null)
                continue;

            trackedNotification.IsRead = true;
            _workspacePortalRepository.UpdateWorkspaceNotification(trackedNotification);
        }

        await _unitOfWork.CommitAsync();

        if (hasUnreadNotifications)
        {
            await _workspaceNotificationRealtimeNotifier.NotifyNotificationsChangedAsync(userId);
        }
    }

    public async Task<WalletSummaryDto> GetWalletSummaryAsync(string userId)
    {
        var transactions = await _workspacePortalRepository.GetWalletTransactionsByUserIdAsync(userId);

        var available = transactions
            .Where(transaction => transaction.Status == "completed")
            .Sum(transaction => transaction.Type == "withdrawal" || transaction.Type == "fee"
                ? -transaction.Amount
                : transaction.Amount);

        var pending = transactions
            .Where(transaction => transaction.Status == "pending" || transaction.Status == "processing")
            .Sum(transaction => transaction.Amount);

        var thisMonth = transactions
            .Where(transaction =>
                transaction.Type == "income" &&
                transaction.Status == "completed" &&
                transaction.CreatedAt.Month == DateTime.UtcNow.Month &&
                transaction.CreatedAt.Year == DateTime.UtcNow.Year)
            .Sum(transaction => transaction.Amount);

        return new WalletSummaryDto
        {
            AvailableBalance = FormatMoney(available),
            PendingClearance = FormatMoney(pending),
            ThisMonthInflow = FormatMoney(thisMonth)
        };
    }

    public async Task<List<WalletTransactionDto>> GetTransactionsAsync(string userId, string? type, string? status)
    {
        var transactions = await _workspacePortalRepository.GetWalletTransactionsByUserIdAsync(userId);
        var normalizedType = NormalizeFilter(type);
        var normalizedStatus = NormalizeFilter(status);

        return transactions
            .Where(transaction => normalizedType == "all" || transaction.Type.Equals(normalizedType, StringComparison.OrdinalIgnoreCase))
            .Where(transaction => normalizedStatus == "all" || transaction.Status.Equals(normalizedStatus, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(transaction => transaction.CreatedAt)
            .Select(MapTransaction)
            .ToList();
    }

    public async Task<WalletTransactionDto> CreateWithdrawalAsync(string userId, decimal amount)
    {
        if (amount <= 0)
            throw new InvalidOperationException("Withdrawal amount must be greater than zero.");

        var transaction = new WalletTransaction
        {
            UserId = userId,
            Type = "withdrawal",
            Title = "Wallet withdrawal request",
            Amount = amount,
            Status = "processing",
            Method = "Manual review"
        };

        await _workspacePortalRepository.AddWalletTransactionAsync(transaction);
        await _unitOfWork.CommitAsync();

        var notification = new WorkspaceNotification
        {
            UserId = userId,
            Type = "payment",
            Title = "Withdrawal request received",
            Message = $"Your payout request for {FormatMoney(amount)} is now under review."
        };

        await _workspacePortalRepository.AddWorkspaceNotificationAsync(notification);
        await _unitOfWork.CommitAsync();
        await _workspaceNotificationRealtimeNotifier.NotifyNotificationsChangedAsync(userId);

        return MapTransaction(transaction);
    }

    public async Task<WorkspaceReviewsResponseDto> GetReviewsAsync(string userId, string? role, string? rating)
    {
        var reviews = await EnsureReviewsAsync(userId);
        var normalizedRole = NormalizeFilter(role);
        var normalizedRating = NormalizeFilter(rating);

        var items = reviews
            .OrderByDescending(review => review.Status.Equals("featured", StringComparison.OrdinalIgnoreCase))
            .ThenByDescending(review => review.CreatedAt)
            .Select(MapReview)
            .Where(review => normalizedRole == "all" || review.Role == normalizedRole)
            .Where(review => normalizedRating == "all" || review.Rating.ToString() == normalizedRating)
            .ToList();

        var average = reviews.Count == 0 ? 0 : reviews.Average(review => review.Rating);

        return new WorkspaceReviewsResponseDto
        {
            Items = items,
            Summary = new WorkspaceReviewSummaryDto
            {
                AverageRating = average == 0 ? "0.0" : average.ToString("0.0"),
                Total = reviews.Count,
                Featured = reviews.Count(review => review.Status.Equals("featured", StringComparison.OrdinalIgnoreCase)),
                FiveStar = reviews.Count(review => review.Rating == 5)
            }
        };
    }

    public async Task<WorkspaceReviewDto> ToggleFeaturedAsync(string userId, Guid reviewId)
    {
        var review = await _workspacePortalRepository.GetWorkspaceReviewByIdAsync(reviewId, userId);
        if (review is null)
            throw new KeyNotFoundException("Review was not found.");

        review.Status = review.Status.Equals("featured", StringComparison.OrdinalIgnoreCase)
            ? "visible"
            : "featured";

        _workspacePortalRepository.UpdateWorkspaceReview(review);
        await _unitOfWork.CommitAsync();

        return MapReview(review);
    }

    public async Task<SecuritySettingsDto> GetSecuritySettingsAsync(string userId)
    {
        var preference = await EnsureSecurityPreferenceAsync(userId);
        return MapSecurity(preference);
    }

    public async Task<SecuritySettingsDto> UpdateSecuritySettingsAsync(string userId, UpdateSecuritySettingsRequestDto request)
    {
        var preference = await EnsureSecurityPreferenceAsync(userId, trackForUpdate: true);

        if (request.TwoFactorEnabled.HasValue)
        {
            preference.TwoFactorEnabled = request.TwoFactorEnabled.Value;
        }

        if (request.LoginAlerts.HasValue)
        {
            preference.LoginAlerts = request.LoginAlerts.Value;
        }

        if (request.SessionLock.HasValue)
        {
            preference.SessionLock = request.SessionLock.Value;
        }

        _workspacePortalRepository.UpdateUserSecurityPreference(preference);
        await _unitOfWork.CommitAsync();

        return MapSecurity(preference);
    }

    public async Task<List<SecuritySessionDto>> GetSecuritySessionsAsync(string userId)
    {
        var tokens = await _workspacePortalRepository.GetRefreshTokensByUserIdAsync(userId);

        return tokens
            .OrderByDescending(token => token.CreatedAt)
            .Take(8)
            .Select((token, index) => new SecuritySessionDto
            {
                Id = token.Id,
                Device = index == 0 ? "Current browser session" : $"Browser session {index + 1}",
                Location = "Detected from active sign-in",
                LastActive = FormatDate(token.CreatedAt),
                IsCurrent = index == 0 && !token.IsRevoked
            })
            .ToList();
    }

    public async Task RevokeSessionAsync(string userId, Guid sessionId)
    {
        var token = await _workspacePortalRepository.GetRefreshTokenByIdForUserAsync(sessionId, userId);
        if (token is null)
            throw new KeyNotFoundException("Session was not found.");

        token.IsRevoked = true;
        token.RevokedAt = DateTime.UtcNow;
        _workspacePortalRepository.UpdateRefreshToken(token);
        await _unitOfWork.CommitAsync();
        await _workspaceNotificationRealtimeNotifier.NotifyNotificationsChangedAsync(userId);
    }

    public async Task UpdatePasswordAsync(string userId, UpdateWorkspacePasswordRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.CurrentPassword))
            throw new InvalidOperationException("Current password is required.");

        if (string.IsNullOrWhiteSpace(request.NewPassword))
            throw new InvalidOperationException("New password is required.");

        if (request.NewPassword != request.ConfirmPassword)
            throw new InvalidOperationException("Password confirmation does not match.");

        await _userCredentialService.ChangePasswordAsync(userId, request.CurrentPassword, request.NewPassword);

        await _workspacePortalRepository.AddWorkspaceNotificationAsync(new WorkspaceNotification
        {
            UserId = userId,
            Type = "security",
            Title = "Password updated",
            Message = "Your account password was changed successfully."
        });

        await _unitOfWork.CommitAsync();
    }

    private async Task<List<WorkspaceNotification>> EnsureNotificationsAsync(string userId)
    {
        var notifications = await _workspacePortalRepository.GetWorkspaceNotificationsByUserIdAsync(userId);
        if (notifications.Count > 0)
            return notifications;

        var user = await _workspacePortalRepository.GetUserByIdAsync(userId)
            ?? throw new KeyNotFoundException("User not found.");

        var jobs = await _workspacePortalRepository.GetJobPostsByUserIdAsync(userId);

        var seedNotifications = new List<WorkspaceNotification>
        {
            new()
            {
                UserId = userId,
                Type = "general",
                Title = "Welcome to your workspace",
                Message = "Messages, orders and verification updates will appear here as your activity grows."
            },
            new()
            {
                UserId = userId,
                Type = "security",
                Title = user.VerificationStatus == UserVerificationStatus.Verified ? "Verification completed" : "Verification recommended",
                Message = user.VerificationStatus == UserVerificationStatus.Verified
                    ? "Your account is verified and ready for job posting."
                    : "Submit a verification ticket to unlock job posting and build more trust."
            }
        };

        if (jobs.Count > 0)
        {
            seedNotifications.Add(new WorkspaceNotification
            {
                UserId = userId,
                Type = "order",
                Title = "Your job posts are live",
                Message = $"{jobs.Count} job post(s) are now available in your workspace overview."
            });
        }

        foreach (var notification in seedNotifications)
        {
            await _workspacePortalRepository.AddWorkspaceNotificationAsync(notification);
        }

        await _unitOfWork.CommitAsync();
        await _workspaceNotificationRealtimeNotifier.NotifyNotificationsChangedAsync(userId);
        return await _workspacePortalRepository.GetWorkspaceNotificationsByUserIdAsync(userId);
    }

    private async Task<List<WorkspaceReview>> EnsureReviewsAsync(string userId)
    {
        return await _workspacePortalRepository.GetWorkspaceReviewsByUserIdAsync(userId);
    }

    private async Task<UserSecurityPreference> EnsureSecurityPreferenceAsync(string userId, bool trackForUpdate = false)
    {
        var preference = trackForUpdate
            ? await _workspacePortalRepository.GetUserSecurityPreferenceForUpdateAsync(userId)
            : await _workspacePortalRepository.GetUserSecurityPreferenceByUserIdAsync(userId);

        if (preference is not null)
            return preference;

        var createdPreference = new UserSecurityPreference
        {
            UserId = userId,
            TwoFactorEnabled = false,
            LoginAlerts = true,
            SessionLock = false
        };

        await _workspacePortalRepository.AddUserSecurityPreferenceAsync(createdPreference);
        await _unitOfWork.CommitAsync();

        return trackForUpdate
            ? await _workspacePortalRepository.GetUserSecurityPreferenceForUpdateAsync(userId) ?? createdPreference
            : await _workspacePortalRepository.GetUserSecurityPreferenceByUserIdAsync(userId) ?? createdPreference;
    }

    private static WorkspaceOrderItemDto MapOwnerOrder(JobPost job)
    {
        var isExpired = job.ExpiresAt.HasValue && job.ExpiresAt <= DateTime.UtcNow;
        var status = job.Status switch
        {
            JobStatus.Active when job.Visibility == JobVisibility.Visible && !isExpired => "active",
            JobStatus.Active when isExpired => "completed",
            JobStatus.Pending => "review",
            JobStatus.Closed => "completed",
            _ => "active"
        };

        return new WorkspaceOrderItemDto
        {
            Id = job.Id,
            ConversationId = null,
            Title = job.Title,
            Client = "Posted by you",
            Freelancer = "Open collaboration",
            Status = status,
            Role = "owner",
            Stage = status == "completed" ? "delivered" : status == "review" ? "review" : "in-progress",
            Budget = FormatMoney(job.Budget),
            Progress = status == "completed" ? 100 : status == "review" ? 70 : 35,
            DueDate = string.IsNullOrWhiteSpace(job.ProjectLength) ? "Flexible" : job.ProjectLength!,
            Priority = job.Budget >= 1000 ? "high" : job.Budget >= 300 ? "medium" : "low",
            Category = job.Category?.Name ?? "General",
            LastUpdate = string.IsNullOrWhiteSpace(job.Description)
                ? "Job scope is ready for collaboration."
                : job.Description.Length > 120 ? job.Description[..120] + "..." : job.Description,
            DetailSlug = BuildJobSlug(job),
            ImageUrl = ResolveOrderImageUrl(job, null),
            OrderNumber = string.Empty,
            TermsVersion = string.Empty,
            HasDocument = false,
            DocumentStatus = string.Empty,
            DocumentDownloadUrl = string.Empty
        };
    }

    private static WorkspaceOrderItemDto MapParticipantOrder(WorkspaceProposal proposal)
    {
        var status = NormalizeProposalStatus(proposal.Status);
        var targetJob = proposal.JobPost;
        var targetTalent = proposal.TalentProfile;
        var collaboratorName = targetJob?.User is not null
            ? GetDisplayName(targetJob.User)
            : targetTalent?.User is not null
                ? GetDisplayName(targetTalent.User)
                : "Collaboration";

        var category = targetJob?.Category?.Name
            ?? targetTalent?.MainSkill
            ?? "General";
        var dueDate = !string.IsNullOrWhiteSpace(targetJob?.ProjectLength)
            ? targetJob.ProjectLength!
            : "In chat";
        var updateText = !string.IsNullOrWhiteSpace(targetJob?.Description)
            ? (targetJob.Description!.Length > 120 ? targetJob.Description[..120] + "..." : targetJob.Description!)
            : "This hire request is linked to your workspace conversation.";

        return new WorkspaceOrderItemDto
        {
            Id = proposal.Id,
            ConversationId = proposal.ConversationId,
            Title = string.IsNullOrWhiteSpace(proposal.Title) ? "Hire request" : proposal.Title,
            Client = "You",
            Freelancer = collaboratorName,
            Status = status,
            Role = "participant",
            Stage = status == "completed" ? "delivered" : status == "review" ? "review" : "in-progress",
            Budget = FormatMoney(proposal.Amount),
            Progress = status == "completed" ? 100 : status == "review" ? 55 : 30,
            DueDate = dueDate,
            Priority = proposal.Amount >= 1000 ? "high" : proposal.Amount >= 300 ? "medium" : "low",
            Category = category,
            LastUpdate = updateText,
            DetailSlug = targetJob is not null
                ? BuildJobSlug(targetJob)
                : targetTalent is not null
                    ? BuildProfileSlug(targetTalent)
                    : string.Empty,
            ImageUrl = ResolveOrderImageUrl(targetJob, targetTalent),
            OrderNumber = proposal.OrderNumber ?? string.Empty,
            TermsVersion = proposal.TermsVersion ?? string.Empty,
            HasDocument = false,
            DocumentStatus = string.Empty,
            DocumentDownloadUrl = string.Empty
        };
    }

    private static List<WorkspaceOrderItemDto> ApplyOrderSort(List<WorkspaceOrderItemDto> items, string? sort)
    {
        var normalizedSort = NormalizeFilter(sort);

        return normalizedSort switch
        {
            "deadline" => items.OrderBy(item => item.DueDate).ToList(),
            "budget" => items.OrderByDescending(item => ParseMoney(item.Budget)).ToList(),
            "progress" => items.OrderByDescending(item => item.Progress).ToList(),
            _ => items.OrderByDescending(item => item.Progress).ThenByDescending(item => ParseMoney(item.Budget)).ToList()
        };
    }

    private static string NormalizeProposalStatus(string? status)
    {
        var normalizedStatus = NormalizeFilter(status);

        return normalizedStatus switch
        {
            "pending" => "review",
            "review" => "review",
            "accepted" => "active",
            "active" => "active",
            "in-progress" => "active",
            "in_progress" => "active",
            "completed" => "completed",
            "closed" => "completed",
            "rejected" => "completed",
            "cancelled" => "completed",
            _ => "active"
        };
    }

    private static WorkspaceNotificationDto MapNotification(WorkspaceNotification notification)
    {
        return new WorkspaceNotificationDto
        {
            Id = notification.Id,
            Type = NormalizeFilter(notification.Type),
            Title = notification.Title,
            Message = notification.Message,
            IsRead = notification.IsRead,
            CreatedAt = FormatDate(notification.CreatedAt)
        };
    }

    private static WalletTransactionDto MapTransaction(WalletTransaction transaction)
    {
        return new WalletTransactionDto
        {
            Id = transaction.Id,
            Type = NormalizeFilter(transaction.Type),
            Title = transaction.Title,
            Amount = FormatMoney(transaction.Amount),
            Currency = string.IsNullOrWhiteSpace(transaction.Currency) ? "USD" : transaction.Currency,
            Status = NormalizeFilter(transaction.Status),
            Method = transaction.Method ?? string.Empty,
            Reference = transaction.Reference ?? string.Empty,
            Provider = transaction.Provider ?? string.Empty,
            CreatedAt = FormatDate(transaction.CreatedAt)
        };
    }

    private static WorkspaceReviewDto MapReview(WorkspaceReview review)
    {
        return new WorkspaceReviewDto
        {
            Id = review.Id,
            Author = review.Author,
            Project = review.Project,
            Role = NormalizeFilter(review.Role),
            Rating = review.Rating,
            Status = NormalizeFilter(review.Status),
            CreatedAt = FormatDate(review.CreatedAt),
            Comment = review.Comment
        };
    }

    private static SecuritySettingsDto MapSecurity(UserSecurityPreference preference)
    {
        return new SecuritySettingsDto
        {
            TwoFactorEnabled = preference.TwoFactorEnabled,
            LoginAlerts = preference.LoginAlerts,
            SessionLock = preference.SessionLock
        };
    }

    private static string NormalizeFilter(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? "all" : value.Trim().ToLowerInvariant();
    }

    private static string ResolveOrderImageUrl(JobPost? jobPost, TalentProfile? talentProfile)
    {
        if (jobPost is not null)
        {
            var mediaUrl = jobPost.MediaItems
                .Where(item => !item.IsDeleted && !string.IsNullOrWhiteSpace(item.FileUrl))
                .OrderByDescending(item => item.IsPrimary)
                .ThenBy(item => item.SortOrder)
                .Select(item => item.FileUrl)
                .FirstOrDefault();

            if (!string.IsNullOrWhiteSpace(mediaUrl))
            {
                return mediaUrl;
            }

            if (!string.IsNullOrWhiteSpace(jobPost.CoverImageUrl))
            {
                return jobPost.CoverImageUrl;
            }
        }

        if (!string.IsNullOrWhiteSpace(talentProfile?.ImageUrl))
        {
            return talentProfile.ImageUrl!;
        }

        if (!string.IsNullOrWhiteSpace(talentProfile?.User?.AvatarUrl))
        {
            return talentProfile.User.AvatarUrl!;
        }

        if (!string.IsNullOrWhiteSpace(jobPost?.User?.AvatarUrl))
        {
            return jobPost.User.AvatarUrl!;
        }

        return string.Empty;
    }

    private static decimal ParseMoney(string value)
    {
        var digits = new string(value.Where(character => char.IsDigit(character) || character == '.').ToArray());
        return decimal.TryParse(digits, out var amount) ? amount : 0;
    }

    private static string FormatMoney(decimal amount)
    {
        var roundedAmount = Math.Round(amount, 2);
        var sign = roundedAmount < 0 ? "-" : string.Empty;
        return $"{sign}${Math.Abs(roundedAmount):0.##}";
    }

    private static string FormatDate(DateTime dateTime)
    {
        return dateTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm");
    }

    private static string GetDisplayName(AppUser user)
    {
        var fullName = $"{user.Name} {user.Surname}".Trim();
        return string.IsNullOrWhiteSpace(fullName)
            ? user.UserName ?? user.Email ?? "Member"
            : fullName;
    }

    private static string BuildProfileSlug(TalentProfile profile)
    {
        var display = $"{GetDisplayName(profile.User)}-{profile.Title}";
        var normalized = RemoveDiacritics(display).ToLowerInvariant().Trim();
        normalized = normalized.Replace("&", " and ");
        normalized = NonAlphaNumericRegex.Replace(normalized, "-");
        return normalized.Trim('-');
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
}
