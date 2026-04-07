using FreelanceAze_Backend.Application.DTOs.Workspace;

namespace FreelanceAze_Backend.Application.Interfaces.Services.Workspace;

public interface IWorkspaceOrderDocumentWorkerService
{
    Task<WorkspaceOrderDocumentWorkItemDto> PrepareWorkItemAsync(Guid proposalId, string initiatedByUserId, CancellationToken cancellationToken = default);
    Task<WorkspaceOrderDocumentDto> CompleteWorkItemAsync(Guid proposalId, WorkspaceOrderDocumentCompletionRequestDto request, CancellationToken cancellationToken = default);
}
