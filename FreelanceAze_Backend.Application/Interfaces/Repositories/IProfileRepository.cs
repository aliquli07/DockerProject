using FreelanceAze_Backend.Domain.Entities;

namespace FreelanceAze_Backend.Application.Interfaces.Repositories;

public interface IProfileRepository
{
    Task<AppUser?> GetByIdAsync(string userId);
    Task<AppUser?> GetForUpdateAsync(string userId);
    Task<List<string>> GetRoleNamesAsync(string userId);
    void AddTalentProfile(TalentProfile talentProfile);
    void Update(AppUser user);
}
