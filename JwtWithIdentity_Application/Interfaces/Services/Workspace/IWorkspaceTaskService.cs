using JwtWithIdentity_Application.DTOs.Workspace;

namespace JwtWithIdentity_Application.Interfaces.Services.Workspace;

public interface IWorkspaceTaskService
{
    Task<WorkspaceTaskMetaDto> GetMetaAsync();
    Task<WorkspaceTaskCreatedDto> CreateTaskAsync(string userId, CreateWorkspaceTaskRequestDto request);
}
