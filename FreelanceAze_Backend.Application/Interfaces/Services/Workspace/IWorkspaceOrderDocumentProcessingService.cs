using FreelanceAze_Backend.Application.DTOs.Workspace;

namespace FreelanceAze_Backend.Application.Interfaces.Services.Workspace;

public interface IWorkspaceOrderDocumentProcessingService
{
    Task<WorkspaceOrderDocumentDto> ProcessOrderDocumentAsync(Guid proposalId, string initiatedByUserId, CancellationToken cancellationToken = default);
}
