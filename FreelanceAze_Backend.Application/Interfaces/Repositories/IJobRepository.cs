using FreelanceAze_Backend.Domain.Entities;

namespace FreelanceAze_Backend.Application.Interfaces.Repositories;

public interface IJobRepository : IGenericRepository<JobPost>
{
    Task<List<JobPost>> GetAllAsync(string? search = null, Guid? categoryId = null, string? status = null);
    Task<List<JobPost>> GetByOwnerIdAsync(string ownerId);
    new Task<JobPost?> GetByIdAsync(Guid id);
    Task<JobPost?> GetByIdForUpdateAsync(Guid id);
}
