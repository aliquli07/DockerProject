using FreelanceAze_Backend.Application.Interfaces.Repositories;
using FreelanceAze_Backend.Domain.Entities;
using FreelanceAze_Backend.Domain.Enums;
using FreelanceAze_Backend.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace FreelanceAze_Backend.Persistence.Repositories;

public class WorkspaceTaskRepository : IWorkspaceTaskRepository
{
    private readonly AppDbContext _context;

    public WorkspaceTaskRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Category>> GetActiveCategoriesAsync()
    {
        return await _context.Categories
            .AsNoTracking()
            .Where(category => !category.IsDeleted && category.Status == CategoryStatus.Active)
            .OrderBy(category => category.Name)
            .ToListAsync();
    }

    public async Task<Category?> GetActiveCategoryByNameAsync(string categoryName)
    {
        var normalizedCategoryName = categoryName.Trim().ToLowerInvariant();

        return await _context.Categories
            .FirstOrDefaultAsync(category =>
                !category.IsDeleted &&
                category.Status == CategoryStatus.Active &&
                category.Name.ToLower() == normalizedCategoryName);
    }

    public async Task<AppUser?> GetUserByIdAsync(string userId)
    {
        return await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(user => user.Id == userId);
    }

    public async Task<AppUser?> GetUserByIdForUpdateAsync(string userId)
    {
        return await _context.Users
            .FirstOrDefaultAsync(user => user.Id == userId);
    }

    public async Task<int> CountActiveVisibleJobsAsync(string userId, DateTime utcNow)
    {
        return await _context.JobPosts.CountAsync(job =>
            !job.IsDeleted &&
            job.UserId == userId &&
            job.Status == JobStatus.Active &&
            job.Visibility == JobVisibility.Visible &&
            (!job.ExpiresAt.HasValue || job.ExpiresAt > utcNow));
    }

    public async Task AddAsync(JobPost jobPost)
    {
        await _context.JobPosts.AddAsync(jobPost);
    }

    public void UpdateUser(AppUser user)
    {
        _context.Users.Update(user);
    }
}
