namespace JwtWithIdentity_Application.DTOs.Workspace;

public class MarkConversationReadResponseDto
{
    public Guid Id { get; set; }
    public int UnreadCount { get; set; }
}
