using System.Linq.Expressions;
using FreelanceAze_Backend.Application.Interfaces.Repositories;
using FreelanceAze_Backend.Domain.Common;
using FreelanceAze_Backend.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace FreelanceAze_Backend.Persistence.Repositories;

public class GenericReadRepository<TEntity> : EntityRepositoryBase<TEntity>, IGenericReadRepository<TEntity>
    where TEntity : BaseEntity
{
    public GenericReadRepository(AppDbContext context) : base(context)
    {
    }

    public virtual async Task<List<TEntity>> GetAllAsync(Expression<Func<TEntity, bool>>? predicate = null)
    {
        var query = ActiveQuery(asNoTracking: true);

        if (predicate is not null)
        {
            query = query.Where(predicate);
        }

        return await query.ToListAsync();
    }

    public virtual async Task<TEntity?> GetByIdAsync(Guid id)
    {
        return await ActiveQuery(asNoTracking: true)
            .FirstOrDefaultAsync(entity => entity.Id == id);
    }

    public virtual IQueryable<TEntity> GetQueryable()
    {
        return ActiveQuery(asNoTracking: true);
    }
}
