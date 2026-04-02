using FreelanceAze_Backend.Domain.Entities;

namespace FreelanceAze_Backend.Application.Interfaces.Repositories;

public interface IWorkspaceTaskRepository : IGenericWriteRepository<JobPost>
{
    Task<List<Category>> GetActiveCategoriesAsync();
    Task<Category?> GetActiveCategoryByNameAsync(string categoryName);
    Task<AppUser?> GetUserByIdAsync(string userId);
    Task<AppUser?> GetUserByIdForUpdateAsync(string userId);
    Task<int> CountActiveVisibleJobsAsync(string userId, DateTime utcNow);
    void UpdateUser(AppUser user);
}
