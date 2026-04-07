using FreelanceAze_Backend.Application.Interfaces.Infrastructure;
using FreelanceAze_Backend.Application.Interfaces.Services.Workspace;

namespace FreelanceAze_Backend.Infrastructure.Services.Documents;

internal sealed class InlineOrderDocumentGenerationQueue : IOrderDocumentGenerationQueue
{
    private readonly IWorkspaceOrderDocumentProcessingService _workspaceOrderDocumentProcessingService;

    public InlineOrderDocumentGenerationQueue(IWorkspaceOrderDocumentProcessingService workspaceOrderDocumentProcessingService)
    {
        _workspaceOrderDocumentProcessingService = workspaceOrderDocumentProcessingService;
    }

    public Task EnqueueAsync(Guid proposalId, string initiatedByUserId, CancellationToken cancellationToken = default)
    {
        return _workspaceOrderDocumentProcessingService.ProcessOrderDocumentAsync(proposalId, initiatedByUserId, cancellationToken);
    }
}
