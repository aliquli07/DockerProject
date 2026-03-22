using JwtWithIdentity_Application.Interfaces.Repositories;
using JwtWithIdentity_Domain.Entities;
using JwtWithIdentity_Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace JwtWithIdentity_Persistence.Repositories;

public class AppMediaRepository : IAppMediaRepository
{
    private readonly AppDbContext _context;

    public AppMediaRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(AppMedia media)
    {
        await _context.AppMedias.AddAsync(media);
    }

    public async Task<AppMedia?> GetByIdAsync(Guid id)
    {
        return await _context.AppMedias
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
    }

    public async Task<bool> ExistsAsync(Guid id)
    {
        return await _context.AppMedias
            .AnyAsync(x => x.Id == id && !x.IsDeleted);
    }
}