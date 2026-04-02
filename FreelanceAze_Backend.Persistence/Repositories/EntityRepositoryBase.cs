using FreelanceAze_Backend.Domain.Common;
using FreelanceAze_Backend.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace FreelanceAze_Backend.Persistence.Repositories;

public abstract class EntityRepositoryBase<TEntity>(AppDbContext context) : RepositoryBase(context)
    where TEntity : BaseEntity
{
    protected DbSet<TEntity> Table => Set<TEntity>();

    protected IQueryable<TEntity> ActiveQuery(bool asNoTracking = false) => ActiveQuery<TEntity>(asNoTracking);
}
