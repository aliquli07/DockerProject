using FreelanceAze_Backend.Application.Interfaces.Repositories;
using FreelanceAze_Backend.Domain.Entities;
using FreelanceAze_Backend.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace FreelanceAze_Backend.Persistence.Repositories;

public class AppMediaRepository : GenericWriteRepository<AppMedia>, IAppMediaRepository
{
    public AppMediaRepository(AppDbContext context) : base(context)
    {
    }

    public override async Task<AppMedia?> GetByIdAsync(Guid id)
    {
        return await ActiveQuery(asNoTracking: true)
            .FirstOrDefaultAsync(media => media.Id == id);
    }

    public async Task<bool> ExistsAsync(Guid id)
    {
        return await Table.AnyAsync(media => media.Id == id && !media.IsDeleted);
    }
}
