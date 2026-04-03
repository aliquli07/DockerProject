using FreelanceAze_Backend.Application.DTOs.Workspace;

namespace FreelanceAze_Backend.Application.Interfaces.Services.Workspace;

public interface IWorkspaceOrderDocumentService
{
    Task<WorkspaceOrderDocumentDto> GenerateOrderDocumentAsync(Guid proposalId, string initiatedByUserId, CancellationToken cancellationToken = default);
    Task<WorkspaceOrderDocumentDownloadDto> DownloadOrderDocumentAsync(string userId, Guid proposalId, CancellationToken cancellationToken = default);
}
