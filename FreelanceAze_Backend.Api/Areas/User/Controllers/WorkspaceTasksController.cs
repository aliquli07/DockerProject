using FreelanceAze_Backend.Application.Common.Responses;
using FreelanceAze_Backend.Application.DTOs.Workspace;
using FreelanceAze_Backend.Application.Interfaces.Services.Workspace;
using Microsoft.AspNetCore.Mvc;

namespace FreelanceAze_Backend.Api.Areas.User.Controllers;

[Route("api/workspace/tasks")]
public class WorkspaceTasksController : UserAreaControllerBase
{
    private readonly IWorkspaceTaskService _workspaceTaskService;

    public WorkspaceTasksController(IWorkspaceTaskService workspaceTaskService)
    {
        _workspaceTaskService = workspaceTaskService;
    }

    [HttpGet("meta")]
    [AuditTrail("Workspace", "iş elanı meta məlumatlarının oxunması", "İş elanı meta məlumatları oxundu.", FailureMessage = "İş elanı meta məlumatlarını oxumaq mümkün olmadı.", IncludeRequestData = false)]
    public async Task<IActionResult> GetMeta()
    {
        var result = await _workspaceTaskService.GetMetaAsync();
        return Ok(ApiResponse<WorkspaceTaskMetaDto>.Succeed(result));
    }

    [HttpPost]
    [AuditTrail("Workspace", "iş elanının yaradılması", "Yeni iş elanı yaradıldı.", FailureMessage = "İş elanını yaratmaq mümkün olmadı.")]
    public async Task<IActionResult> Create([FromBody] CreateWorkspaceTaskRequestDto request)
    {
        if (!TryGetCurrentUserId(out var userId))
            return UnauthorizedResponse();

        var result = await _workspaceTaskService.CreateTaskAsync(userId, request);
        return Ok(ApiResponse<WorkspaceTaskCreatedDto>.Succeed(result, "Task created successfully."));
    }
}
