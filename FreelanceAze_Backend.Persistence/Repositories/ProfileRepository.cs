using FreelanceAze_Backend.Application.Interfaces.Repositories;
using FreelanceAze_Backend.Domain.Entities;
using FreelanceAze_Backend.Persistence.Context;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FreelanceAze_Backend.Persistence.Repositories;

public class ProfileRepository(AppDbContext context) : RepositoryBase(context), IProfileRepository
{
    public Task<AppUser?> GetByIdAsync(string userId) =>
        Query<AppUser>(asNoTracking: true)
            .Include(user => user.TalentProfile)
            .FirstOrDefaultAsync(user => user.Id == userId);

    public Task<AppUser?> GetForUpdateAsync(string userId) =>
        Query<AppUser>()
            .Include(user => user.TalentProfile)
            .FirstOrDefaultAsync(user => user.Id == userId);

    public async Task<List<string>> GetRoleNamesAsync(string userId)
    {
        return await (from userRole in Query<IdentityUserRole<string>>(asNoTracking: true)
                      join role in Query<IdentityRole>(asNoTracking: true)
                          on userRole.RoleId equals role.Id
                      where userRole.UserId == userId
                      select role.Name ?? string.Empty)
            .ToListAsync();
    }

    public void AddTalentProfile(TalentProfile talentProfile) => AddEntity(talentProfile);

    public void Update(AppUser user) => UpdateEntity(user);
}
