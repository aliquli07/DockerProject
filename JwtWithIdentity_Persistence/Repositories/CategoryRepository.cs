using JwtWithIdentity_Application.Interfaces.Repositories;
using JwtWithIdentity_Domain.Entities;
using JwtWithIdentity_Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace JwtWithIdentity_Persistence.Repositories;

public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
{
    public CategoryRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null)
    {
        var normalizedName = name.Trim().ToLower();

        return await _table.AnyAsync(x =>
            !x.IsDeleted &&
            x.Name.ToLower() == normalizedName &&
            (!excludeId.HasValue || x.Id != excludeId.Value));
    }
}