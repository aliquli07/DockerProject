using FreelanceAze_Backend.Application.Interfaces.Repositories;
using FreelanceAze_Backend.Domain.Entities;
using FreelanceAze_Backend.Domain.Enums;
using FreelanceAze_Backend.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace FreelanceAze_Backend.Persistence.Repositories;

public class WorkspaceTaskRepository(AppDbContext context)
    : GenericWriteRepository<JobPost>(context), IWorkspaceTaskRepository
{
    public Task<List<Category>> GetActiveCategoriesAsync() =>
        ActiveQuery<Category>(asNoTracking: true)
            .Where(category => category.Status == CategoryStatus.Active)
            .OrderBy(category => category.Name)
            .ToListAsync();

    public async Task<Category?> GetActiveCategoryByNameAsync(string categoryName)
    {
        var normalizedCategoryName = categoryName.Trim().ToLowerInvariant();

        return await ActiveQuery<Category>()
            .FirstOrDefaultAsync(category =>
                category.Status == CategoryStatus.Active &&
                category.Name.ToLower() == normalizedCategoryName);
    }

    public Task<AppUser?> GetUserByIdAsync(string userId) =>
        Query<AppUser>(asNoTracking: true)
            .FirstOrDefaultAsync(user => user.Id == userId);

    public Task<AppUser?> GetUserByIdForUpdateAsync(string userId) =>
        Query<AppUser>()
            .FirstOrDefaultAsync(user => user.Id == userId);

    public Task<int> CountActiveVisibleJobsAsync(string userId, DateTime utcNow) =>
        ActiveQuery()
            .CountAsync(job =>
            job.UserId == userId &&
            job.Status == JobStatus.Active &&
            job.Visibility == JobVisibility.Visible &&
            (!job.ExpiresAt.HasValue || job.ExpiresAt > utcNow));

    public void UpdateUser(AppUser user) => UpdateEntity(user);
}
