using FreelanceAze_Backend.Domain.Common;

namespace FreelanceAze_Backend.Domain.Entities;

public class ConversationMessage : BaseEntity
{
    public Guid ConversationId { get; set; }
    public Conversation Conversation { get; set; } = null!;

    public string SenderUserId { get; set; } = null!;
    public AppUser SenderUser { get; set; } = null!;

    public string Text { get; set; } = null!;
}
