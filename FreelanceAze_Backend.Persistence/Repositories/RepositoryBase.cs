using FreelanceAze_Backend.Domain.Common;
using FreelanceAze_Backend.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace FreelanceAze_Backend.Persistence.Repositories;

public abstract class RepositoryBase(AppDbContext context)
{
    protected AppDbContext Context { get; } = context;

    protected DbSet<TEntity> Set<TEntity>() where TEntity : class => Context.Set<TEntity>();

    protected IQueryable<TEntity> Query<TEntity>(bool asNoTracking = false)
        where TEntity : class
    {
        var query = Set<TEntity>().AsQueryable();
        return asNoTracking ? query.AsNoTracking() : query;
    }

    protected IQueryable<TEntity> ActiveQuery<TEntity>(bool asNoTracking = false)
        where TEntity : BaseEntity
    {
        var query = Query<TEntity>(asNoTracking).Where(entity => !entity.IsDeleted);
        return query;
    }

    protected void AddEntity<TEntity>(TEntity entity) where TEntity : class => Set<TEntity>().Add(entity);

    protected Task AddEntityAsync<TEntity>(TEntity entity) where TEntity : class => Set<TEntity>().AddAsync(entity).AsTask();

    protected void UpdateEntity<TEntity>(TEntity entity) where TEntity : class => Set<TEntity>().Update(entity);

    protected void RemoveEntity<TEntity>(TEntity entity) where TEntity : class => Set<TEntity>().Remove(entity);
}
