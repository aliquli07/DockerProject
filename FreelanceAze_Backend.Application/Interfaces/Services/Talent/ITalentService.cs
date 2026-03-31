using FreelanceAze_Backend.Application.Common.Responses;
using FreelanceAze_Backend.Application.DTOs.Talent;

namespace FreelanceAze_Backend.Application.Interfaces.Services.Talent;

public interface ITalentService
{
    Task<PagedResultDto<AdminTalentDto>> GetAllAsync(AdminTalentFilterDto request);
    Task<AdminTalentDto?> GetByIdAsync(Guid id);
    Task<AdminTalentDto> CreateAsync(CreateAdminTalentRequestDto request);
    Task<AdminTalentDto> UpdateAsync(Guid id, UpdateAdminTalentRequestDto request);
    Task<AdminTalentDto> ChangeStatusAsync(Guid id, ChangeAdminTalentStatusRequestDto request);
    Task<AdminTalentDto> ChangeFeaturedAsync(Guid id, ChangeAdminTalentFeaturedRequestDto request);
    Task<AdminTalentDto> UpdateAvatarAsync(Guid id, UpdateAdminTalentAvatarRequestDto request);
    Task DeleteAsync(Guid id);
}
