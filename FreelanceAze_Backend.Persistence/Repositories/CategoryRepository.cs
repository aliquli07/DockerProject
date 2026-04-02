using FreelanceAze_Backend.Application.Interfaces.Repositories;
using FreelanceAze_Backend.Domain.Entities;
using FreelanceAze_Backend.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace FreelanceAze_Backend.Persistence.Repositories;

public class CategoryRepository : GenericWriteRepository<Category>, ICategoryRepository
{
    public CategoryRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null)
    {
        var normalizedName = name.Trim().ToLower();

        return await Table.AnyAsync(x =>
            !x.IsDeleted &&
            x.Name.ToLower() == normalizedName &&
            (!excludeId.HasValue || x.Id != excludeId.Value));
    }
}
