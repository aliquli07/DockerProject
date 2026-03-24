using JwtWithIdentity_Application.Interfaces.Repositories;
using JwtWithIdentity_Domain.Entities;
using JwtWithIdentity_Domain.Enums;
using JwtWithIdentity_Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace JwtWithIdentity_Persistence.Repositories;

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
            .FirstOrDefaultAsync(user => user.Id == userId);
    }

    public async Task AddAsync(JobPost jobPost)
    {
        await _context.JobPosts.AddAsync(jobPost);
    }
}
