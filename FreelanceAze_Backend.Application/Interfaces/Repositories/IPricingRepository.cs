using FreelanceAze_Backend.Domain.Entities;

namespace FreelanceAze_Backend.Application.Interfaces.Repositories;

public interface IPricingRepository : IGenericReadRepository<PricingPackage>, IGenericWriteRepository<PricingPackage>
{
    Task<List<PricingPackage>> GetAllAsync(string? search = null, string? status = null);
    Task<PricingPackage?> GetByIdForUpdateAsync(Guid id);
}
