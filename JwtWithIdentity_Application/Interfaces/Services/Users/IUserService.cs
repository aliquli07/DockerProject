using JwtWithIdentity_Application.DTOs.Users;

namespace JwtWithIdentity_Application.Interfaces.Services.Users;

public interface IUserService
{
    Task<List<UserListItemDto>> GetAllAsync();
    Task<UserListItemDto?> GetByIdAsync(string id);
}