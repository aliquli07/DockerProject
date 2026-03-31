using FreelanceAze_Backend.Application.Interfaces.Repositories;
using FreelanceAze_Backend.Persistence.Context;

namespace FreelanceAze_Backend.Persistence.unitofwork;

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