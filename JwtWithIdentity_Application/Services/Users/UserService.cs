using JwtWithIdentity_Application.DTOs.Users;
using JwtWithIdentity_Application.Interfaces.Repositories;
using JwtWithIdentity_Application.Interfaces.Services.Users;

namespace JwtWithIdentity_Application.Services.Users;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<List<UserListItemDto>> GetAllAsync()
    {
        var users = await _userRepository.GetAllAsync();

        return users.Select(x => new UserListItemDto
        {
            Id = x.Id,
            FullName = $"{x.Name} {x.Surname}".Trim(),
            UserName = x.UserName ?? string.Empty,
            Email = x.Email ?? string.Empty,
            Country = x.Country,
            Status = x.Status.ToString(),
            CreatedAt = x.CreatedAt
        }).ToList();
    }

    public async Task<UserListItemDto?> GetByIdAsync(string id)
    {
        var user = await _userRepository.GetByIdAsync(id);

        if (user is null)
            return null;

        return new UserListItemDto
        {
            Id = user.Id,
            FullName = $"{user.Name} {user.Surname}".Trim(),
            UserName = user.UserName ?? string.Empty,
            Email = user.Email ?? string.Empty,
            Country = user.Country,
            Status = user.Status.ToString(),
            CreatedAt = user.CreatedAt
        };
    }
}