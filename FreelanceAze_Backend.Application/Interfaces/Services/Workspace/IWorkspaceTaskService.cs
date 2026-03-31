using FreelanceAze_Backend.Application.DTOs.Workspace;

namespace FreelanceAze_Backend.Application.Interfaces.Services.Workspace;

public interface IWorkspaceTaskService
{
    Task<WorkspaceTaskMetaDto> GetMetaAsync();
    Task<WorkspaceTaskCreatedDto> CreateTaskAsync(string userId, CreateWorkspaceTaskRequestDto request);
}
