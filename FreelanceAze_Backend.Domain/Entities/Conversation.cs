using FreelanceAze_Backend.Domain.Common;

namespace FreelanceAze_Backend.Domain.Entities;

public class Conversation : BaseEntity
{
    public string Title { get; set; } = null!;
    public string Status { get; set; } = "Active";

    public string UserOneId { get; set; } = null!;
    public AppUser UserOne { get; set; } = null!;

    public string UserTwoId { get; set; } = null!;
    public AppUser UserTwo { get; set; } = null!;

    public DateTime? UserOneLastReadAt { get; set; }
    public DateTime? UserTwoLastReadAt { get; set; }

    public ICollection<ConversationMessage> Messages { get; set; } = new List<ConversationMessage>();
}
