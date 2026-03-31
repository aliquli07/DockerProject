using FreelanceAze_Backend.Domain.Entities;

namespace FreelanceAze_Backend.Application.Interfaces.Repositories;

public interface IUserRepository
{
    Task<List<AppUser>> GetAllAsync(
        string? search = null,
        string? role = null,
        string? status = null,
        string? verificationStatus = null);
    Task<AppUser?> GetByIdAsync(string id);
    Task<AppUser?> GetByIdForUpdateAsync(string id);
    Task<bool> ExistsByEmailAsync(string email, string? excludeUserId = null);
    Task<bool> ExistsByUserNameAsync(string userName, string? excludeUserId = null);
    Task<Dictionary<string, string>> GetPrimaryRolesAsync(IEnumerable<string> userIds);
    void Update(AppUser user);
    Task DeleteAsync(AppUser user);
}
