using FreelanceAze_Backend.Domain.Entities;

namespace FreelanceAze_Backend.Application.Interfaces.Repositories;

public interface ITalentRepository : IGenericRepository<TalentProfile>
{
    Task<List<TalentProfile>> GetAllAsync(string? search = null, string? status = null, string? featured = null);
    new Task<TalentProfile?> GetByIdAsync(Guid id);
    Task<TalentProfile?> GetByIdForUpdateAsync(Guid id);
}
