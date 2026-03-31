using FreelanceAze_Backend.Domain.Entities;

namespace FreelanceAze_Backend.Application.Interfaces.Repositories;

public interface IPricingRepository : IGenericRepository<PricingPackage>
{
    Task<List<PricingPackage>> GetAllAsync(string? search = null, string? status = null);
    new Task<PricingPackage?> GetByIdAsync(Guid id);
    Task<PricingPackage?> GetByIdForUpdateAsync(Guid id);
}
