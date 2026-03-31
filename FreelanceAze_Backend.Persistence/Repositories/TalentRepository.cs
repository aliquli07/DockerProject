using FreelanceAze_Backend.Application.Interfaces.Repositories;
using FreelanceAze_Backend.Domain.Entities;
using FreelanceAze_Backend.Domain.Enums;
using FreelanceAze_Backend.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace FreelanceAze_Backend.Persistence.Repositories;

public class TalentRepository : GenericRepository<TalentProfile>, ITalentRepository
{
    public TalentRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<List<TalentProfile>> GetAllAsync(string? search = null, string? status = null, string? featured = null)
    {
        var query = _table
            .AsNoTracking()
            .Include(talent => talent.User)
            .Where(talent => !talent.IsDeleted);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var normalizedSearch = search.Trim().ToLowerInvariant();

            query = query.Where(talent =>
                ((talent.User.Name + " " + talent.User.Surname).Trim()).ToLower().Contains(normalizedSearch) ||
                talent.Title.ToLower().Contains(normalizedSearch) ||
                talent.MainSkill.ToLower().Contains(normalizedSearch));
        }

        if (TryParseStatus(status, out var parsedStatus))
            query = query.Where(talent => talent.Status == parsedStatus);

        if (!string.IsNullOrWhiteSpace(featured) && !string.Equals(featured, "all", StringComparison.OrdinalIgnoreCase))
        {
            var shouldBeFeatured = string.Equals(featured, "featured", StringComparison.OrdinalIgnoreCase);
            query = query.Where(talent => talent.IsFeatured == shouldBeFeatured);
        }

        return await query
            .OrderByDescending(talent => talent.IsFeatured)
            .ThenByDescending(talent => talent.Rating)
            .ThenBy(talent => talent.Title)
            .ToListAsync();
    }

    public override async Task<TalentProfile?> GetByIdAsync(Guid id)
    {
        return await _table
            .AsNoTracking()
            .Include(talent => talent.User)
            .FirstOrDefaultAsync(talent => !talent.IsDeleted && talent.Id == id);
    }

    public async Task<TalentProfile?> GetByIdForUpdateAsync(Guid id)
    {
        return await _table
            .Include(talent => talent.User)
            .FirstOrDefaultAsync(talent => !talent.IsDeleted && talent.Id == id);
    }

    private static bool TryParseStatus(string? rawValue, out TalentStatus status)
    {
        if (string.IsNullOrWhiteSpace(rawValue) || string.Equals(rawValue, "all", StringComparison.OrdinalIgnoreCase))
        {
            status = default;
            return false;
        }

        return Enum.TryParse(rawValue, true, out status);
    }
}
