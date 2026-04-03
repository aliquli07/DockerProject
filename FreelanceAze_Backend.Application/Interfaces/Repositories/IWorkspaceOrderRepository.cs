using FreelanceAze_Backend.Domain.Entities;

namespace FreelanceAze_Backend.Application.Interfaces.Repositories;

public interface IWorkspaceOrderRepository
{
    Task<WorkspaceProposal?> GetProposalByIdAsync(Guid proposalId);
    Task<WorkspaceProposal?> GetProposalByIdForUserAsync(Guid proposalId, string userId);
    Task<WorkspaceProposalDocument?> GetProposalDocumentByProposalIdAsync(Guid proposalId);
    Task AddProposalDocumentAsync(WorkspaceProposalDocument document);
    void UpdateProposalDocument(WorkspaceProposalDocument document);
}
