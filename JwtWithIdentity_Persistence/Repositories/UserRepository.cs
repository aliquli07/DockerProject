using JwtWithIdentity_Application.Common.Constants;
using JwtWithIdentity_Application.Interfaces.Repositories;
using JwtWithIdentity_Domain.Entities;
using JwtWithIdentity_Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace JwtWithIdentity_Persistence.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<AppUser>> GetAllAsync()
    {
        return await _context.Users
            .AsNoTracking()
            .OrderByDescending(user => user.CreatedAt)
            .ToListAsync();
    }

    public async Task<AppUser?> GetByIdAsync(string id)
    {
        return await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(user => user.Id == id);
    }

    public async Task<Dictionary<string, string>> GetPrimaryRolesAsync(IEnumerable<string> userIds)
    {
        var normalizedIds = userIds
            .Where(id => !string.IsNullOrWhiteSpace(id))
            .Distinct()
            .ToList();

        if (normalizedIds.Count == 0)
            return new Dictionary<string, string>();

        var rolePairs = await (from userRole in _context.UserRoles.AsNoTracking()
                               join role in _context.Roles.AsNoTracking() on userRole.RoleId equals role.Id
                               where normalizedIds.Contains(userRole.UserId)
                               select new
                               {
                                   userRole.UserId,
                                   RoleName = role.Name
                               })
            .ToListAsync();

        return rolePairs
            .GroupBy(item => item.UserId)
            .ToDictionary(
                group => group.Key,
                group => group.Any(item => string.Equals(item.RoleName, RoleConstants.Admin, StringComparison.OrdinalIgnoreCase))
                    ? RoleConstants.Admin
                    : RoleConstants.Member);
    }
}
