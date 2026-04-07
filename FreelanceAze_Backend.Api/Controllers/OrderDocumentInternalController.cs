using FreelanceAze_Backend.Api.Filters;
using FreelanceAze_Backend.Application.Common.Responses;
using FreelanceAze_Backend.Application.DTOs.Workspace;
using FreelanceAze_Backend.Application.Interfaces.Services.Workspace;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FreelanceAze_Backend.Api.Controllers;

[ApiController]
[Route("api/internal/order-documents")]
[AllowAnonymous]
[ServiceFilter(typeof(InternalServiceTokenFilter))]
public class OrderDocumentInternalController : ControllerBase
{
    private readonly IWorkspaceOrderDocumentWorkerService _workspaceOrderDocumentWorkerService;

    public OrderDocumentInternalController(IWorkspaceOrderDocumentWorkerService workspaceOrderDocumentWorkerService)
    {
        _workspaceOrderDocumentWorkerService = workspaceOrderDocumentWorkerService;
    }

    [HttpGet("{proposalId:guid}/work-item")]
    public async Task<IActionResult> GetWorkItem(
        Guid proposalId,
        [FromQuery] string initiatedByUserId,
        CancellationToken cancellationToken)
    {
        var result = await _workspaceOrderDocumentWorkerService.PrepareWorkItemAsync(proposalId, initiatedByUserId, cancellationToken);
        return Ok(ApiResponse<WorkspaceOrderDocumentWorkItemDto>.Succeed(result));
    }

    [HttpPost("{proposalId:guid}/completion")]
    public async Task<IActionResult> CompleteWorkItem(
        Guid proposalId,
        [FromBody] WorkspaceOrderDocumentCompletionRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await _workspaceOrderDocumentWorkerService.CompleteWorkItemAsync(proposalId, request, cancellationToken);
        return Ok(ApiResponse<WorkspaceOrderDocumentDto>.Succeed(result));
    }
}
