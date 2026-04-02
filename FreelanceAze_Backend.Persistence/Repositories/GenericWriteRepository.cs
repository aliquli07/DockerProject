using FreelanceAze_Backend.Application.Interfaces.Repositories;
using FreelanceAze_Backend.Domain.Common;
using FreelanceAze_Backend.Persistence.Context;

namespace FreelanceAze_Backend.Persistence.Repositories;

public class GenericWriteRepository<TEntity> : GenericReadRepository<TEntity>, IGenericWriteRepository<TEntity>
    where TEntity : BaseEntity
{
    public GenericWriteRepository(AppDbContext context) : base(context)
    {
    }

    public virtual async Task AddAsync(TEntity entity)
    {
        await Table.AddAsync(entity);
    }

    public virtual void Update(TEntity entity)
    {
        Table.Update(entity);
    }

    public virtual void SoftDelete(TEntity entity)
    {
        entity.IsDeleted = true;
        Table.Update(entity);
    }
}
