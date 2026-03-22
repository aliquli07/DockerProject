using JwtWithIdentity_Domain.Entities;

namespace JwtWithIdentity_Application.Interfaces.Repositories;

public interface IAppMediaRepository
{
    Task AddAsync(AppMedia media);
    Task<AppMedia?> GetByIdAsync(Guid id);
    Task<bool> ExistsAsync(Guid id);
}