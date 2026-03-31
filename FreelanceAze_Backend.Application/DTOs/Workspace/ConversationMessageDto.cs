namespace FreelanceAze_Backend.Application.DTOs.Workspace;

public class ConversationMessageDto
{
    public Guid Id { get; set; }
    public string Sender { get; set; } = null!;
    public string Direction { get; set; } = null!;
    public string Text { get; set; } = null!;
    public string SentAt { get; set; } = string.Empty;
    public bool IsRead { get; set; }
}
