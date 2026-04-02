using FreelanceAze_Backend.Domain.Entities;

namespace FreelanceAze_Backend.Application.Interfaces.Repositories;

public interface ICategoryRepository : IGenericReadRepository<Category>, IGenericWriteRepository<Category>
{
    Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null);
}
