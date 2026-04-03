using FreelanceAze_Backend.Domain.Common;

namespace FreelanceAze_Backend.Domain.Entities;

public class WorkspaceProposal : BaseEntity
{
    public string UserId { get; set; } = null!;
    public AppUser User { get; set; } = null!;

    public Guid? TalentProfileId { get; set; }
    public TalentProfile? TalentProfile { get; set; }

    public Guid? JobPostId { get; set; }
    public JobPost? JobPost { get; set; }

    public Guid ConversationId { get; set; }
    public Conversation Conversation { get; set; } = null!;

    public string Title { get; set; } = null!;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "USD";
    public string Status { get; set; } = "pending";
    public string OrderNumber { get; set; } = null!;
    public bool TermsAccepted { get; set; }
    public DateTime? TermsAcceptedAt { get; set; }
    public string TermsVersion { get; set; } = null!;

    public ICollection<WorkspaceProposalDocument> Documents { get; set; } = new List<WorkspaceProposalDocument>();
}
