using FreelanceAze_Backend.Application.Interfaces.Repositories;
using FreelanceAze_Backend.Domain.Entities;
using FreelanceAze_Backend.Domain.Enums;
using FreelanceAze_Backend.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace FreelanceAze_Backend.Persistence.Repositories;

public class JobRepository : GenericRepository<JobPost>, IJobRepository
{
    public JobRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<List<JobPost>> GetAllAsync(string? search = null, Guid? categoryId = null, string? status = null)
    {
        var query = _table
            .AsNoTracking()
            .Include(job => job.Category)
            .Include(job => job.User)
            .Include(job => job.MediaItems.Where(media => !media.IsDeleted))
            .Where(job => !job.IsDeleted);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var normalizedSearch = search.Trim().ToLowerInvariant();

            query = query.Where(job =>
                job.Title.ToLower().Contains(normalizedSearch) ||
                job.Description.ToLower().Contains(normalizedSearch) ||
                job.Category.Name.ToLower().Contains(normalizedSearch) ||
                ((job.User.Name + " " + job.User.Surname).Trim()).ToLower().Contains(normalizedSearch));
        }

        if (categoryId.HasValue)
            query = query.Where(job => job.CategoryId == categoryId.Value);

        if (TryParseStatus(status, out var parsedStatus))
            query = query.Where(job => job.Status == parsedStatus);

        return await query
            .OrderByDescending(job => job.UpdatedAt ?? job.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<JobPost>> GetByOwnerIdAsync(string ownerId)
    {
        return await _table
            .AsNoTracking()
            .Include(job => job.Category)
            .Include(job => job.User)
            .Include(job => job.MediaItems.Where(media => !media.IsDeleted))
            .Where(job => !job.IsDeleted && job.UserId == ownerId)
            .OrderByDescending(job => job.UpdatedAt ?? job.CreatedAt)
            .ToListAsync();
    }

    public override async Task<JobPost?> GetByIdAsync(Guid id)
    {
        return await _table
            .AsNoTracking()
            .Include(job => job.Category)
            .Include(job => job.User)
            .Include(job => job.MediaItems.Where(media => !media.IsDeleted))
            .FirstOrDefaultAsync(job => !job.IsDeleted && job.Id == id);
    }

    public async Task<JobPost?> GetByIdForUpdateAsync(Guid id)
    {
        return await _table
            .Include(job => job.Category)
            .Include(job => job.User)
            .Include(job => job.MediaItems.Where(media => !media.IsDeleted))
            .FirstOrDefaultAsync(job => !job.IsDeleted && job.Id == id);
    }

    private static bool TryParseStatus(string? rawValue, out JobStatus status)
    {
        if (string.IsNullOrWhiteSpace(rawValue) || string.Equals(rawValue, "all", StringComparison.OrdinalIgnoreCase))
        {
            status = default;
            return false;
        }

        return Enum.TryParse(rawValue, true, out status);
    }
}
