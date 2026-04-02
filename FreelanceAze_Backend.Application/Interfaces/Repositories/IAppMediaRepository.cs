using FreelanceAze_Backend.Domain.Entities;

namespace FreelanceAze_Backend.Application.Interfaces.Repositories;

public interface IAppMediaRepository : IGenericReadRepository<AppMedia>, IGenericWriteRepository<AppMedia>
{
    Task<bool> ExistsAsync(Guid id);
}
