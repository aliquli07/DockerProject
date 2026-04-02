using FreelanceAze_Backend.Domain.Entities;

namespace FreelanceAze_Backend.Application.Interfaces.Repositories;

public interface ITalentRepository : IGenericReadRepository<TalentProfile>, IGenericWriteRepository<TalentProfile>
{
    Task<List<TalentProfile>> GetAllAsync(string? search = null, string? status = null, string? featured = null);
    Task<TalentProfile?> GetByIdForUpdateAsync(Guid id);
}
