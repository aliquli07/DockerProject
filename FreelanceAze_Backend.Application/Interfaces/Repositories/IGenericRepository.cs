using System.Linq.Expressions;
using FreelanceAze_Backend.Domain.Common;

namespace FreelanceAze_Backend.Application.Interfaces.Repositories;

public interface IGenericRepository<T> where T : BaseEntity
{
    Task<List<T>> GetAllAsync(Expression<Func<T, bool>>? predicate = null);
    Task<T?> GetByIdAsync(Guid id);
    IQueryable<T> GetQueryable();
    Task AddAsync(T entity);
    void Update(T entity);
    void SoftDelete(T entity);
}