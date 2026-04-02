namespace FreelanceAze_Backend.Application.DTOs.Profile;

public class ProfileTaskItemDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Budget { get; set; } = string.Empty;
}

public class ProfileListingItemDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Budget { get; set; } = string.Empty;
    public string UpdatedAt { get; set; } = string.Empty;
}

public class UpdateProfileListingStatusRequestDto
{
    public string Status { get; set; } = string.Empty;
}

public class ProfileProposalItemDto
{
    public Guid Id { get; set; }
    public string JobTitle { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Amount { get; set; } = string.Empty;
    public string SubmittedAt { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
}

public class UpdateProfileProposalStatusRequestDto
{
    public string Status { get; set; } = string.Empty;
}

public class ProfileReviewItemDto
{
    public Guid Id { get; set; }
    public string Author { get; set; } = string.Empty;
    public string Project { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Comment { get; set; } = string.Empty;
    public string CreatedAt { get; set; } = string.Empty;
    public string TimeAgo { get; set; } = string.Empty;
}

public class ProfileSavedItemDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Meta { get; set; } = string.Empty;
}

public class ProfileNotificationItemDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public bool IsRead { get; set; }
}

public class MarkProfileNotificationReadRequestDto
{
    public bool? IsRead { get; set; }
}

public class ProfileMessageItemDto
{
    public Guid Id { get; set; }
    public string Sender { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public string TimeAgo { get; set; } = string.Empty;
}

public class MarkProfileMessageReadRequestDto
{
    public bool? IsRead { get; set; }
}
