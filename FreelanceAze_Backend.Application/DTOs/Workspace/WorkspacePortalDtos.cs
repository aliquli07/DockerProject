namespace FreelanceAze_Backend.Application.DTOs.Workspace;

public class WorkspaceOrderItemDto
{
    public Guid Id { get; set; }
    public Guid? ConversationId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Client { get; set; } = string.Empty;
    public string Freelancer { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Stage { get; set; } = string.Empty;
    public string Budget { get; set; } = string.Empty;
    public int Progress { get; set; }
    public string DueDate { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string LastUpdate { get; set; } = string.Empty;
    public string DetailSlug { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public string OrderNumber { get; set; } = string.Empty;
    public string TermsVersion { get; set; } = string.Empty;
    public bool HasDocument { get; set; }
    public string DocumentStatus { get; set; } = string.Empty;
    public string DocumentDownloadUrl { get; set; } = string.Empty;
}

public class WorkspaceOrderSummaryDto
{
    public int Active { get; set; }
    public int Review { get; set; }
    public int Completed { get; set; }
    public string TotalValue { get; set; } = "$0";
}

public class WorkspaceOrdersResponseDto
{
    public List<WorkspaceOrderItemDto> Items { get; set; } = new();
    public WorkspaceOrderSummaryDto Summary { get; set; } = new();
}

public class WorkspaceNotificationDto
{
    public Guid Id { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public string CreatedAt { get; set; } = string.Empty;
}

public class WorkspaceNotificationSummaryDto
{
    public int Unread { get; set; }
    public int Payments { get; set; }
    public int Security { get; set; }
}

public class WorkspaceNotificationsResponseDto
{
    public List<WorkspaceNotificationDto> Items { get; set; } = new();
    public WorkspaceNotificationSummaryDto Summary { get; set; } = new();
}

public class WalletSummaryDto
{
    public string AvailableBalance { get; set; } = "$0";
    public string PendingClearance { get; set; } = "$0";
    public string ThisMonthInflow { get; set; } = "$0";
}

public class WalletTransactionDto
{
    public Guid Id { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Amount { get; set; } = string.Empty;
    public string Currency { get; set; } = "USD";
    public string Status { get; set; } = string.Empty;
    public string Method { get; set; } = string.Empty;
    public string Reference { get; set; } = string.Empty;
    public string Provider { get; set; } = string.Empty;
    public string CreatedAt { get; set; } = string.Empty;
}

public class CreateWithdrawalRequestDto
{
    public decimal Amount { get; set; }
}

public class WorkspaceReviewDto
{
    public Guid Id { get; set; }
    public string Author { get; set; } = string.Empty;
    public string Project { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string Status { get; set; } = string.Empty;
    public string CreatedAt { get; set; } = string.Empty;
    public string Comment { get; set; } = string.Empty;
}

public class WorkspaceReviewSummaryDto
{
    public string AverageRating { get; set; } = "0.0";
    public int Total { get; set; }
    public int Featured { get; set; }
    public int FiveStar { get; set; }
}

public class WorkspaceReviewsResponseDto
{
    public List<WorkspaceReviewDto> Items { get; set; } = new();
    public WorkspaceReviewSummaryDto Summary { get; set; } = new();
}

public class SecuritySettingsDto
{
    public bool TwoFactorEnabled { get; set; }
    public bool LoginAlerts { get; set; }
    public bool SessionLock { get; set; }
}

public class UpdateSecuritySettingsRequestDto
{
    public bool? TwoFactorEnabled { get; set; }
    public bool? LoginAlerts { get; set; }
    public bool? SessionLock { get; set; }
}

public class SecuritySessionDto
{
    public Guid Id { get; set; }
    public string Device { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string LastActive { get; set; } = string.Empty;
    public bool IsCurrent { get; set; }
}

public class UpdateWorkspacePasswordRequestDto
{
    public string CurrentPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
    public string ConfirmPassword { get; set; } = string.Empty;
}
