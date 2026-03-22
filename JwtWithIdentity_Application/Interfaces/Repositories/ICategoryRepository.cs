using JwtWithIdentity_Domain.Entities;

namespace JwtWithIdentity_Application.Interfaces.Repositories;

public interface ICategoryRepository : IGenericRepository<Category>
{
    Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null);
}