using System.Linq.Expressions;
using FreelanceAze_Backend.Application.Interfaces.Repositories;
using FreelanceAze_Backend.Domain.Common;
using FreelanceAze_Backend.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace FreelanceAze_Backend.Persistence.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
{
    protected readonly AppDbContext _context;
    protected readonly DbSet<T> _table;

    public GenericRepository(AppDbContext context)
    {
        _context = context;
        _table = _context.Set<T>();
    }

    public virtual async Task<List<T>> GetAllAsync(Expression<Func<T, bool>>? predicate = null)
    {
        IQueryable<T> query = _table.Where(x => !x.IsDeleted);

        if (predicate is not null)
            query = query.Where(predicate);

        return await query.AsNoTracking().ToListAsync();
    }

    public virtual async Task<T?> GetByIdAsync(Guid id)
    {
        return await _table.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
    }

    public virtual IQueryable<T> GetQueryable()
    {
        return _table.Where(x => !x.IsDeleted).AsQueryable();
    }

    public virtual async Task AddAsync(T entity)
    {
        await _table.AddAsync(entity);
    }

    public virtual void Update(T entity)
    {
        _table.Update(entity);
    }

    public virtual void SoftDelete(T entity)
    {
        entity.IsDeleted = true;
        _table.Update(entity);
    }
}
