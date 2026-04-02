using FreelanceAze_Backend.Application.Interfaces.Repositories;
using FreelanceAze_Backend.Domain.Entities;
using FreelanceAze_Backend.Domain.Enums;
using FreelanceAze_Backend.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace FreelanceAze_Backend.Persistence.Repositories;

public class MarketplaceCatalogRepository : IMarketplaceCatalogRepository
{
    private readonly AppDbContext _context;

    public MarketplaceCatalogRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Category>> GetActiveCategoriesAsync()
    {
        var nowUtc = DateTime.UtcNow;

        return await _context.Categories
            .AsNoTracking()
            .Include(category => category.JobPosts.Where(job =>
                !job.IsDeleted &&
                job.Status == JobStatus.Active &&
                job.Visibility == JobVisibility.Visible &&
                (!job.ExpiresAt.HasValue || job.ExpiresAt > nowUtc)))
            .Where(category => !category.IsDeleted)
            .OrderBy(category => category.Name)
            .ToListAsync();
    }

    public async Task<List<TalentProfile>> GetTalentProfilesAsync()
    {
        var nowUtc = DateTime.UtcNow;

        return await _context.TalentProfiles
            .AsNoTracking()
            .Include(profile => profile.User)
                .ThenInclude(user => user.JobPosts.Where(job =>
                    !job.IsDeleted &&
                    job.Status == JobStatus.Active &&
                    job.Visibility == JobVisibility.Visible &&
                    (!job.ExpiresAt.HasValue || job.ExpiresAt > nowUtc)))
                .ThenInclude(job => job.Category)
            .Include(profile => profile.User)
                .ThenInclude(user => user.JobPosts.Where(job =>
                    !job.IsDeleted &&
                    job.Status == JobStatus.Active &&
                    job.Visibility == JobVisibility.Visible &&
                    (!job.ExpiresAt.HasValue || job.ExpiresAt > nowUtc)))
                .ThenInclude(job => job.MediaItems.Where(item => !item.IsDeleted))
            .Where(profile => !profile.IsDeleted && profile.User.Status != UserStatus.Blocked)
            .OrderByDescending(profile => profile.IsFeatured)
            .ThenByDescending(profile => profile.Rating)
            .ThenBy(profile => profile.Title)
            .ToListAsync();
    }

    public async Task<TalentProfile?> GetTalentProfileByIdAsync(Guid talentProfileId)
    {
        var nowUtc = DateTime.UtcNow;

        return await _context.TalentProfiles
            .AsNoTracking()
            .Include(profile => profile.User)
                .ThenInclude(user => user.JobPosts.Where(job =>
                    !job.IsDeleted &&
                    job.Status == JobStatus.Active &&
                    job.Visibility == JobVisibility.Visible &&
                    (!job.ExpiresAt.HasValue || job.ExpiresAt > nowUtc)))
                .ThenInclude(job => job.Category)
            .Include(profile => profile.User)
                .ThenInclude(user => user.JobPosts.Where(job =>
                    !job.IsDeleted &&
                    job.Status == JobStatus.Active &&
                    job.Visibility == JobVisibility.Visible &&
                    (!job.ExpiresAt.HasValue || job.ExpiresAt > nowUtc)))
                .ThenInclude(job => job.MediaItems.Where(item => !item.IsDeleted))
            .FirstOrDefaultAsync(profile => !profile.IsDeleted && profile.Id == talentProfileId);
    }

    public async Task<List<AppUser>> GetActiveUsersAsync()
    {
        var nowUtc = DateTime.UtcNow;

        return await _context.Users
            .AsNoTracking()
            .Include(user => user.TalentProfile)
            .Include(user => user.JobPosts.Where(job =>
                !job.IsDeleted &&
                (!job.ExpiresAt.HasValue || job.ExpiresAt > nowUtc)))
                .ThenInclude(job => job.Category)
            .Include(user => user.JobPosts.Where(job =>
                !job.IsDeleted &&
                (!job.ExpiresAt.HasValue || job.ExpiresAt > nowUtc)))
                .ThenInclude(job => job.MediaItems.Where(item => !item.IsDeleted))
            .Where(user => user.Status != UserStatus.Blocked)
            .OrderByDescending(user => user.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<PricingPackage>> GetActivePricingPackagesAsync()
    {
        return await _context.PricingPackages
            .AsNoTracking()
            .Include(packageItem => packageItem.Features.OrderBy(feature => feature.SortOrder))
            .Where(packageItem => !packageItem.IsDeleted)
            .OrderBy(packageItem => packageItem.Price)
            .ToListAsync();
    }

    public async Task<List<JobPost>> GetVisibleJobPostsAsync(int limit)
    {
        var safeLimit = Math.Clamp(limit, 1, 12);
        var nowUtc = DateTime.UtcNow;

        return await _context.JobPosts
            .Include(job => job.Category)
            .Include(job => job.MediaItems.Where(item => !item.IsDeleted))
            .Include(job => job.User)
                .ThenInclude(user => user.TalentProfile)
            .Where(job =>
                !job.IsDeleted &&
                job.Status == JobStatus.Active &&
                job.Visibility == JobVisibility.Visible &&
                (!job.ExpiresAt.HasValue || job.ExpiresAt > nowUtc) &&
                job.User.Status != UserStatus.Blocked)
            .OrderByDescending(job => job.UpdatedAt ?? job.CreatedAt)
            .Take(safeLimit)
            .ToListAsync();
    }

    public async Task<JobPost?> GetVisibleJobPostByIdAsync(Guid jobPostId)
    {
        var nowUtc = DateTime.UtcNow;

        return await _context.JobPosts
            .Include(job => job.Category)
            .Include(job => job.MediaItems.Where(item => !item.IsDeleted))
            .Include(job => job.User)
                .ThenInclude(user => user.TalentProfile)
            .Include(job => job.User)
                .ThenInclude(user => user.JobPosts.Where(ownerJob =>
                    !ownerJob.IsDeleted &&
                    ownerJob.Status == JobStatus.Active &&
                    ownerJob.Visibility == JobVisibility.Visible &&
                    (!ownerJob.ExpiresAt.HasValue || ownerJob.ExpiresAt > nowUtc)))
                .ThenInclude(ownerJob => ownerJob.Category)
            .Include(job => job.User)
                .ThenInclude(user => user.JobPosts.Where(ownerJob =>
                    !ownerJob.IsDeleted &&
                    ownerJob.Status == JobStatus.Active &&
                    ownerJob.Visibility == JobVisibility.Visible &&
                    (!ownerJob.ExpiresAt.HasValue || ownerJob.ExpiresAt > nowUtc)))
                .ThenInclude(ownerJob => ownerJob.MediaItems.Where(item => !item.IsDeleted))
            .FirstOrDefaultAsync(job =>
                !job.IsDeleted &&
                job.Id == jobPostId &&
                job.Status == JobStatus.Active &&
                job.Visibility == JobVisibility.Visible &&
                (!job.ExpiresAt.HasValue || job.ExpiresAt > nowUtc) &&
                job.User.Status != UserStatus.Blocked);
    }
}
