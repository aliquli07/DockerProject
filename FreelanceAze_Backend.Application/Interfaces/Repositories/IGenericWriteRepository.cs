using FreelanceAze_Backend.Domain.Common;

namespace FreelanceAze_Backend.Application.Interfaces.Repositories;

public interface IGenericWriteRepository<TEntity> where TEntity : BaseEntity
{
    Task AddAsync(TEntity entity);
    void Update(TEntity entity);
    void SoftDelete(TEntity entity);
}
