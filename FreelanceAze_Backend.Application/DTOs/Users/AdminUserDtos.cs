namespace FreelanceAze_Backend.Application.DTOs.Users;

public class AdminUserFilterDto
{
    public string? Search { get; set; }
    public string? Role { get; set; }
    public string? Status { get; set; }
    public string? VerificationStatus { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public class UpdateAdminUserRequestDto
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Status { get; set; } = "active";
    public string? Phone { get; set; }
    public string? Country { get; set; }
    public string? Bio { get; set; }
    public string? AvatarUrl { get; set; }
}

public class ChangeAdminUserStatusRequestDto
{
    public string Status { get; set; } = "active";
}

public class UpdateAdminUserAvatarRequestDto
{
    public string AvatarUrl { get; set; } = string.Empty;
}

public class UpdateAdminUserPasswordRequestDto
{
    public string NewPassword { get; set; } = string.Empty;
    public string ConfirmPassword { get; set; } = string.Empty;
}

public class AdminUserDetailDto : UserListItemDto
{
    public bool HasAdminAccess { get; set; }
    public bool CanPostJobs { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? VerificationRequestedAt { get; set; }
    public DateTime? VerificationReviewedAt { get; set; }
    public string? VerificationNote { get; set; }
    public AdminUserTaskStatsDto TaskStats { get; set; } = new();
    public List<AdminUserTaskSummaryDto> Tasks { get; set; } = new();
}

public class AdminUserTaskStatsDto
{
    public int Total { get; set; }
    public int Active { get; set; }
    public int Pending { get; set; }
    public int Closed { get; set; }
}

public class AdminUserTaskSummaryDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public decimal Budget { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Visibility { get; set; } = string.Empty;
    public string? CoverImageUrl { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
