using FreelanceAze_Backend.Application.Common.Responses;
using FreelanceAze_Backend.Application.DTOs.Workspace;
using FreelanceAze_Backend.Application.Interfaces.Services.Workspace;
using Microsoft.AspNetCore.Mvc;

namespace FreelanceAze_Backend.Api.Areas.User.Controllers;

[Route("api/workspace/notifications")]
public class WorkspaceNotificationsController : UserAreaControllerBase
{
    private readonly IWorkspacePortalService _workspacePortalService;

    public WorkspaceNotificationsController(IWorkspacePortalService workspacePortalService)
    {
        _workspacePortalService = workspacePortalService;
    }

    [HttpGet]
    public async Task<IActionResult> GetNotifications([FromQuery] string? search, [FromQuery] string? type, [FromQuery] string? state)
    {
        if (!TryGetCurrentUserId(out var userId))
            return UnauthorizedResponse();

        var result = await _workspacePortalService.GetNotificationsAsync(userId, search, type, state);
        return Ok(ApiResponse<WorkspaceNotificationsResponseDto>.Succeed(result));
    }

    [HttpPatch("{notificationId:guid}/read")]
    public async Task<IActionResult> MarkRead(Guid notificationId)
    {
        if (!TryGetCurrentUserId(out var userId))
            return UnauthorizedResponse();

        var result = await _workspacePortalService.MarkNotificationReadAsync(userId, notificationId);
        return Ok(ApiResponse<WorkspaceNotificationDto>.Succeed(result));
    }

    [HttpPatch("read-all")]
    public async Task<IActionResult> MarkAllRead()
    {
        if (!TryGetCurrentUserId(out var userId))
            return UnauthorizedResponse();

        await _workspacePortalService.MarkAllNotificationsReadAsync(userId);
        return Ok(ApiResponse<string>.Succeed("ok"));
    }
}
