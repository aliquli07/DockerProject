using FreelanceAze_Backend.Application.Common.Responses;
using FreelanceAze_Backend.Application.DTOs.Workspace;
using FreelanceAze_Backend.Application.Interfaces.Services.Workspace;
using Microsoft.AspNetCore.Mvc;

namespace FreelanceAze_Backend.Api.Areas.User.Controllers;

[Route("api/workspace/subscription")]
public class WorkspaceSubscriptionController : UserAreaControllerBase
{
    private readonly IWorkspaceSubscriptionService _workspaceSubscriptionService;

    public WorkspaceSubscriptionController(IWorkspaceSubscriptionService workspaceSubscriptionService)
    {
        _workspaceSubscriptionService = workspaceSubscriptionService;
    }

    [HttpGet]
    [AuditTrail("Workspace", "subscription overview request", "Workspace subscription overview loaded.", FailureMessage = "Workspace subscription overview could not be loaded.", IncludeRequestData = false)]
    public async Task<IActionResult> GetOverview()
    {
        if (!TryGetCurrentUserId(out var userId))
            return UnauthorizedResponse();

        var result = await _workspaceSubscriptionService.GetOverviewAsync(userId);
        return Ok(ApiResponse<WorkspaceSubscriptionOverviewDto>.Succeed(result));
    }

    [HttpPost("checkout")]
    [AuditTrail("Workspace", "subscription checkout request", "Workspace subscription updated.", FailureMessage = "Workspace subscription update failed.")]
    public async Task<IActionResult> Checkout([FromBody] WorkspaceSubscriptionCheckoutRequestDto request)
    {
        if (!TryGetCurrentUserId(out var userId))
            return UnauthorizedResponse();

        var result = await _workspaceSubscriptionService.CheckoutAsync(userId, request);
        return Ok(ApiResponse<WorkspaceSubscriptionCheckoutResponseDto>.Succeed(result, result.Message));
    }
}
