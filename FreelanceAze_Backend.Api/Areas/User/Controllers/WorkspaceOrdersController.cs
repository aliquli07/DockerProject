using FreelanceAze_Backend.Application.Common.Responses;
using FreelanceAze_Backend.Application.DTOs.Workspace;
using FreelanceAze_Backend.Application.Interfaces.Services.Workspace;
using Microsoft.AspNetCore.Mvc;

namespace FreelanceAze_Backend.Api.Areas.User.Controllers;

[Route("api/workspace/orders")]
public class WorkspaceOrdersController : UserAreaControllerBase
{
    private readonly IWorkspacePortalService _workspacePortalService;

    public WorkspaceOrdersController(IWorkspacePortalService workspacePortalService)
    {
        _workspacePortalService = workspacePortalService;
    }

    [HttpGet]
    public async Task<IActionResult> GetOrders(
        [FromQuery] string? search,
        [FromQuery] string? status,
        [FromQuery] string? role,
        [FromQuery] string? sort)
    {
        if (!TryGetCurrentUserId(out var userId))
            return UnauthorizedResponse();

        var result = await _workspacePortalService.GetOrdersAsync(userId, search, status, role, sort);
        return Ok(ApiResponse<WorkspaceOrdersResponseDto>.Succeed(result));
    }
}
