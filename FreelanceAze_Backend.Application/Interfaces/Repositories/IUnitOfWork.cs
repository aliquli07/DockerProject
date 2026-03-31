namespace FreelanceAze_Backend.Application.Interfaces.Repositories;

public interface IUnitOfWork
{
    Task<int> CommitAsync();
}