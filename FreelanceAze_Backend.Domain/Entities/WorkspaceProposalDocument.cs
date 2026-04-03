using FreelanceAze_Backend.Domain.Common;

namespace FreelanceAze_Backend.Domain.Entities;

public class WorkspaceProposalDocument : BaseEntity
{
    public Guid WorkspaceProposalId { get; set; }
    public WorkspaceProposal WorkspaceProposal { get; set; } = null!;

    public Guid? AppMediaId { get; set; }
    public AppMedia? AppMedia { get; set; }

    public string TemplateVersion { get; set; } = "order-v1";
    public string Status { get; set; } = "pending";
    public string FileName { get; set; } = null!;
    public string? PayloadJson { get; set; }
    public string? ErrorMessage { get; set; }
    public DateTime? GeneratedAt { get; set; }
    public string? GeneratedByUserId { get; set; }
}
