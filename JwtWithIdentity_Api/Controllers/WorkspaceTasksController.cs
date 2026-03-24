using System.Security.Claims;
using JwtWithIdentity_Application.Common.Responses;
using JwtWithIdentity_Application.DTOs.Workspace;
using JwtWithIdentity_Application.Interfaces.Services.Workspace;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtWithIdentity_Api.Controllers;

[ApiController]
[Authorize]
[Route("api/workspace/tasks")]
public class WorkspaceTasksController : ControllerBase
{
    private readonly IWorkspaceTaskService _workspaceTaskService;

    public WorkspaceTasksController(IWorkspaceTaskService workspaceTaskService)
    {
        _workspaceTaskService = workspaceTaskService;
    }

    [HttpGet("meta")]
    public async Task<IActionResult> GetMeta()
    {
        var result = await _workspaceTaskService.GetMetaAsync();
        return Ok(ApiResponse<WorkspaceTaskMetaDto>.Succeed(result));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateWorkspaceTaskRequestDto request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized(ApiResponse<string>.Fail("Unauthorized"));

        var result = await _workspaceTaskService.CreateTaskAsync(userId, request);
        return Ok(ApiResponse<WorkspaceTaskCreatedDto>.Succeed(result, "Task created successfully."));
    }
}
