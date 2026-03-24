using JwtWithIdentity_Domain.Entities;

namespace JwtWithIdentity_Application.Interfaces.Repositories;

public interface IWorkspaceTaskRepository
{
    Task<List<Category>> GetActiveCategoriesAsync();
    Task<Category?> GetActiveCategoryByNameAsync(string categoryName);
    Task<AppUser?> GetUserByIdAsync(string userId);
    Task AddAsync(JobPost jobPost);
}
