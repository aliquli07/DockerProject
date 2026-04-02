using System.Linq.Expressions;
using FreelanceAze_Backend.Domain.Common;

namespace FreelanceAze_Backend.Application.Interfaces.Repositories;

public interface IGenericReadRepository<TEntity> where TEntity : BaseEntity
{
    Task<List<TEntity>> GetAllAsync(Expression<Func<TEntity, bool>>? predicate = null);
    Task<TEntity?> GetByIdAsync(Guid id);
    IQueryable<TEntity> GetQueryable();
}
