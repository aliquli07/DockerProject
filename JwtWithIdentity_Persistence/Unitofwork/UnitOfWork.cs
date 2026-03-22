using JwtWithIdentity_Application.Interfaces.Repositories;
using JwtWithIdentity_Persistence.Context;

namespace JwtWithIdentity_Persistence.unitofwork;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
    }

    public Task<int> CommitAsync()
    {
        return _context.SaveChangesAsync();
    }
}