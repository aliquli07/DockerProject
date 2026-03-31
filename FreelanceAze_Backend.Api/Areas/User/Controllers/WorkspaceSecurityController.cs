using FreelanceAze_Backend.Application.Common.Responses;
using FreelanceAze_Backend.Application.DTOs.Workspace;
using FreelanceAze_Backend.Application.Interfaces.Services.Workspace;
using Microsoft.AspNetCore.Mvc;

namespace FreelanceAze_Backend.Api.Areas.User.Controllers;

[Route("api/workspace/security")]
public class WorkspaceSecurityController : UserAreaControllerBase
{
    private readonly IWorkspacePortalService _workspacePortalService;

    public WorkspaceSecurityController(IWorkspacePortalService workspacePortalService)
    {
        _workspacePortalService = workspacePortalService;
    }

    [HttpGet("settings")]
    public async Task<IActionResult> GetSettings()
    {
        if (!TryGetCurrentUserId(out var userId))
            return UnauthorizedResponse();

        var result = await _workspacePortalService.GetSecuritySettingsAsync(userId);
        return Ok(ApiResponse<SecuritySettingsDto>.Succeed(result));
    }

    [HttpPatch("settings")]
    public async Task<IActionResult> UpdateSettings([FromBody] UpdateSecuritySettingsRequestDto request)
    {
        if (!TryGetCurrentUserId(out var userId))
            return UnauthorizedResponse();

        var result = await _workspacePortalService.UpdateSecuritySettingsAsync(userId, request);
        return Ok(ApiResponse<SecuritySettingsDto>.Succeed(result));
    }

    [HttpGet("sessions")]
    public async Task<IActionResult> GetSessions()
    {
        if (!TryGetCurrentUserId(out var userId))
            return UnauthorizedResponse();

        var result = await _workspacePortalService.GetSecuritySessionsAsync(userId);
        return Ok(ApiResponse<List<SecuritySessionDto>>.Succeed(result));
    }

    [HttpDelete("sessions/{sessionId:guid}")]
    public async Task<IActionResult> RevokeSession(Guid sessionId)
    {
        if (!TryGetCurrentUserId(out var userId))
            return UnauthorizedResponse();

        await _workspacePortalService.RevokeSessionAsync(userId, sessionId);
        return Ok(ApiResponse<string>.Succeed("ok"));
    }

    [HttpPost("settings/password")]
    public async Task<IActionResult> UpdatePassword([FromBody] UpdateWorkspacePasswordRequestDto request)
    {
        if (!TryGetCurrentUserId(out var userId))
            return UnauthorizedResponse();

        await _workspacePortalService.UpdatePasswordAsync(userId, request);
        return Ok(ApiResponse<object>.Succeed(new { updated = true }, "Password updated successfully."));
    }
}
