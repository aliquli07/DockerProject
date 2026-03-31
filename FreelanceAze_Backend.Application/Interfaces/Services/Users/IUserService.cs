using FreelanceAze_Backend.Application.Common.Responses;
using FreelanceAze_Backend.Application.DTOs.Users;

namespace FreelanceAze_Backend.Application.Interfaces.Services.Users;

public interface IUserService
{
    Task<PagedResultDto<UserListItemDto>> GetAllAsync(AdminUserFilterDto request);
    Task<AdminUserDetailDto?> GetByIdAsync(string id);
    Task<UserListItemDto> UpdateAsync(string id, UpdateAdminUserRequestDto request);
    Task<UserListItemDto> ChangeStatusAsync(string id, ChangeAdminUserStatusRequestDto request);
    Task<UserListItemDto> UpdateAvatarAsync(string id, UpdateAdminUserAvatarRequestDto request);
    Task UpdatePasswordAsync(string id, UpdateAdminUserPasswordRequestDto request);
    Task DeleteAsync(string id);
}
