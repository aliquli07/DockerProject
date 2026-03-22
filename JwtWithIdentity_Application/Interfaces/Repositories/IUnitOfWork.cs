namespace JwtWithIdentity_Application.Interfaces.Repositories;

public interface IUnitOfWork
{
    Task<int> CommitAsync();
}