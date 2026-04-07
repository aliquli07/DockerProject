namespace FreelanceAze_Backend.Application.DTOs.Workspace;

public class ConversationListItemDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = null!;
    public string Participant { get; set; } = null!;
    public string AvatarUrl { get; set; } = string.Empty;
    public string Role { get; set; } = "user";
    public int UnreadCount { get; set; }
    public string LastMessage { get; set; } = string.Empty;
    public string UpdatedAt { get; set; } = string.Empty;
    public string Status { get; set; } = "active";
}
