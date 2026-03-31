using FreelanceAze_Backend.Application.Interfaces.Repositories;
using FreelanceAze_Backend.Domain.Entities;
using FreelanceAze_Backend.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace FreelanceAze_Backend.Persistence.Repositories;

public class ProfileRepository : IProfileRepository
{
    private readonly AppDbContext _context;

    public ProfileRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<AppUser?> GetByIdAsync(string userId)
    {
        return await _context.Users
            .AsNoTracking()
            .Include(user => user.TalentProfile)
            .FirstOrDefaultAsync(user => user.Id == userId);
    }

    public async Task<AppUser?> GetForUpdateAsync(string userId)
    {
        return await _context.Users
            .Include(user => user.TalentProfile)
            .FirstOrDefaultAsync(user => user.Id == userId);
    }

    public async Task<List<string>> GetRoleNamesAsync(string userId)
    {
        return await (from userRole in _context.UserRoles
                      join role in _context.Roles on userRole.RoleId equals role.Id
                      where userRole.UserId == userId
                      select role.Name ?? string.Empty)
            .ToListAsync();
    }

    public void AddTalentProfile(TalentProfile talentProfile)
    {
        _context.TalentProfiles.Add(talentProfile);
    }

    public void Update(AppUser user)
    {
        _context.Users.Update(user);
    }
}
