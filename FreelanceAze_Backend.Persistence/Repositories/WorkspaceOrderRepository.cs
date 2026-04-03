using FreelanceAze_Backend.Application.Interfaces.Repositories;
using FreelanceAze_Backend.Domain.Entities;
using FreelanceAze_Backend.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace FreelanceAze_Backend.Persistence.Repositories;

public class WorkspaceOrderRepository(AppDbContext context) : RepositoryBase(context), IWorkspaceOrderRepository
{
    public Task<WorkspaceProposal?> GetProposalByIdAsync(Guid proposalId) =>
        ActiveQuery<WorkspaceProposal>()
            .Include(proposal => proposal.User)
            .Include(proposal => proposal.TalentProfile!)
                .ThenInclude(profile => profile.User)
            .Include(proposal => proposal.JobPost!)
                .ThenInclude(job => job.User)
            .Include(proposal => proposal.JobPost!)
                .ThenInclude(job => job.Category)
            .Include(proposal => proposal.Documents.Where(document => !document.IsDeleted))
                .ThenInclude(document => document.AppMedia)
            .FirstOrDefaultAsync(proposal => proposal.Id == proposalId);

    public Task<WorkspaceProposal?> GetProposalByIdForUserAsync(Guid proposalId, string userId) =>
        ActiveQuery<WorkspaceProposal>(asNoTracking: true)
            .Include(proposal => proposal.User)
            .Include(proposal => proposal.TalentProfile!)
                .ThenInclude(profile => profile.User)
            .Include(proposal => proposal.JobPost!)
                .ThenInclude(job => job.User)
            .Include(proposal => proposal.JobPost!)
                .ThenInclude(job => job.Category)
            .Include(proposal => proposal.Documents.Where(document => !document.IsDeleted))
                .ThenInclude(document => document.AppMedia)
            .FirstOrDefaultAsync(proposal =>
                proposal.Id == proposalId &&
                (proposal.UserId == userId ||
                 (proposal.JobPost != null && proposal.JobPost.UserId == userId) ||
                 (proposal.TalentProfile != null && proposal.TalentProfile.UserId == userId)));

    public Task<WorkspaceProposalDocument?> GetProposalDocumentByProposalIdAsync(Guid proposalId) =>
        ActiveQuery<WorkspaceProposalDocument>()
            .Include(document => document.AppMedia)
            .FirstOrDefaultAsync(document => document.WorkspaceProposalId == proposalId);

    public Task AddProposalDocumentAsync(WorkspaceProposalDocument document) => AddEntityAsync(document);

    public void UpdateProposalDocument(WorkspaceProposalDocument document) => UpdateEntity(document);
}
