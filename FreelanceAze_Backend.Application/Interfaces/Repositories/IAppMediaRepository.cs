using FreelanceAze_Backend.Domain.Entities;

namespace FreelanceAze_Backend.Application.Interfaces.Repositories;

public interface IAppMediaRepository
{
    Task AddAsync(AppMedia media);
    Task<AppMedia?> GetByIdAsync(Guid id);
    Task<bool> ExistsAsync(Guid id);
}