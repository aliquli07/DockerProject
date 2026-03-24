using JwtWithIdentity_Domain.Entities;

namespace JwtWithIdentity_Application.Interfaces.Repositories;

public interface IUserRepository
{
    Task<List<AppUser>> GetAllAsync();
    Task<AppUser?> GetByIdAsync(string id);
    Task<Dictionary<string, string>> GetPrimaryRolesAsync(IEnumerable<string> userIds);
}
