using JwtWithIdentity_Domain.Entities;

namespace JwtWithIdentity_Application.Interfaces.Repositories;

public interface IProfileRepository
{
    Task<AppUser?> GetByIdAsync(string userId);
    Task<AppUser?> GetForUpdateAsync(string userId);
    Task<List<string>> GetRoleNamesAsync(string userId);
    void Update(AppUser user);
}
