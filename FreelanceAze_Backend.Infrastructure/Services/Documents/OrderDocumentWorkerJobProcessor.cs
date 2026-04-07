using FreelanceAze_Backend.Application.DTOs.Workspace;
using FreelanceAze_Backend.Application.Interfaces.Infrastructure;
using Microsoft.Extensions.Logging;

namespace FreelanceAze_Backend.Infrastructure.Services.Documents;

internal sealed class OrderDocumentWorkerJobProcessor
{
    private readonly OrderDocumentWorkerApiClient _apiClient;
    private readonly ILogger<OrderDocumentWorkerJobProcessor> _logger;
    private readonly IOrderPdfGenerator _orderPdfGenerator;

    public OrderDocumentWorkerJobProcessor(
        OrderDocumentWorkerApiClient apiClient,
        IOrderPdfGenerator orderPdfGenerator,
        ILogger<OrderDocumentWorkerJobProcessor> logger)
    {
        _apiClient = apiClient;
        _orderPdfGenerator = orderPdfGenerator;
        _logger = logger;
    }

    public async Task<WorkspaceOrderDocumentDto> ProcessAsync(Guid proposalId, string initiatedByUserId, CancellationToken cancellationToken = default)
    {
        var workItem = await _apiClient.GetWorkItemAsync(proposalId, initiatedByUserId, cancellationToken);
        if (string.Equals(workItem.Status, "ready", StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogInformation("Order document {ProposalId} is already ready. Skipping generation.", proposalId);
            return new WorkspaceOrderDocumentDto
            {
                ProposalId = proposalId,
                OrderNumber = workItem.Payload.OrderNumber,
                Status = "ready",
                TemplateVersion = workItem.Payload.TemplateVersion,
                FileName = workItem.FileName,
                DownloadUrl = $"/api/workspace/orders/{proposalId}/document",
                TermsVersion = workItem.Payload.TermsVersion
            };
        }

        try
        {
            var pdfBytes = await _orderPdfGenerator.GenerateAsync(workItem.Payload, cancellationToken);
            return await _apiClient.CompleteAsync(proposalId, new WorkspaceOrderDocumentCompletionRequestDto
            {
                InitiatedByUserId = initiatedByUserId,
                Status = "ready",
                FileName = workItem.FileName,
                ContentType = "application/pdf",
                PdfBase64 = Convert.ToBase64String(pdfBytes)
            }, cancellationToken);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Failed to generate order PDF for proposal {ProposalId}.", proposalId);
            return await _apiClient.CompleteAsync(proposalId, new WorkspaceOrderDocumentCompletionRequestDto
            {
                InitiatedByUserId = initiatedByUserId,
                Status = "failed",
                FileName = workItem.FileName,
                ErrorMessage = exception.Message
            }, cancellationToken);
        }
    }
}
