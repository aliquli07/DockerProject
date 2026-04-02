using FreelanceAze_Backend.Application.Interfaces.Repositories;
using FreelanceAze_Backend.Domain.Entities;
using FreelanceAze_Backend.Domain.Enums;
using FreelanceAze_Backend.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace FreelanceAze_Backend.Persistence.Repositories;

public class PricingRepository : GenericWriteRepository<PricingPackage>, IPricingRepository
{
    public PricingRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<List<PricingPackage>> GetAllAsync(string? search = null, string? status = null)
    {
        IQueryable<PricingPackage> query = ActiveQuery(asNoTracking: true)
            .Include(packageItem => packageItem.Features.Where(feature => !feature.IsDeleted));

        if (!string.IsNullOrWhiteSpace(search))
        {
            var normalizedSearch = search.Trim().ToLowerInvariant();

            query = query.Where(packageItem =>
                packageItem.Name.ToLower().Contains(normalizedSearch) ||
                (packageItem.Badge ?? string.Empty).ToLower().Contains(normalizedSearch) ||
                packageItem.Features.Any(feature => feature.Text.ToLower().Contains(normalizedSearch)));
        }

        if (TryParseStatus(status, out var parsedStatus))
            query = query.Where(packageItem => packageItem.Status == parsedStatus);

        return await query
            .OrderBy(packageItem => packageItem.Price)
            .ThenBy(packageItem => packageItem.Name)
            .ToListAsync();
    }

    public override async Task<PricingPackage?> GetByIdAsync(Guid id)
    {
        return await ActiveQuery(asNoTracking: true)
            .Include(packageItem => packageItem.Features.Where(feature => !feature.IsDeleted))
            .FirstOrDefaultAsync(packageItem => packageItem.Id == id);
    }

    public async Task<PricingPackage?> GetByIdForUpdateAsync(Guid id)
    {
        return await ActiveQuery()
            .Include(packageItem => packageItem.Features.Where(feature => !feature.IsDeleted))
            .FirstOrDefaultAsync(packageItem => packageItem.Id == id);
    }

    private static bool TryParseStatus(string? rawValue, out PackageStatus status)
    {
        if (string.IsNullOrWhiteSpace(rawValue) || string.Equals(rawValue, "all", StringComparison.OrdinalIgnoreCase))
        {
            status = default;
            return false;
        }

        return Enum.TryParse(rawValue, true, out status);
    }
}
