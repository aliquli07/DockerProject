using FreelanceAze_Backend.Application.Common.Responses;
using FreelanceAze_Backend.Application.DTOs.Job;

namespace FreelanceAze_Backend.Application.Interfaces.Services.Jobs;

public interface IJobService
{
    Task<PagedResultDto<AdminJobDto>> GetAllAsync(AdminJobFilterDto request);
    Task<AdminJobDto?> GetByIdAsync(Guid id);
    Task<AdminJobDto> UpdateAsync(Guid id, UpdateAdminJobRequestDto request);
    Task<AdminJobDto> ChangeStatusAsync(Guid id, ChangeAdminJobStatusRequestDto request);
    Task<AdminJobDto> ChangeVisibilityAsync(Guid id, ChangeAdminJobVisibilityRequestDto request);
    Task<AdminJobDto> AddMediaAsync(Guid id, AddAdminJobMediaRequestDto request);
    Task<AdminJobDto> SetPrimaryMediaAsync(Guid id, Guid mediaId);
    Task<AdminJobDto> ReorderMediaAsync(Guid id, ReorderAdminJobMediaRequestDto request);
    Task DeleteMediaAsync(Guid id, Guid mediaId);
    Task DeleteAsync(Guid id);
}
