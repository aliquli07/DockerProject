using JwtWithIdentity_Application.Common.Constants;
using JwtWithIdentity_Application.DTOs.Users;
using JwtWithIdentity_Application.Interfaces.Repositories;
using JwtWithIdentity_Application.Interfaces.Services.Users;
using JwtWithIdentity_Domain.Entities;
using JwtWithIdentity_Domain.Enums;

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
        var rolesByUserId = await _userRepository.GetPrimaryRolesAsync(users.Select(user => user.Id));

        return users
            .Select(user => MapUser(user, rolesByUserId))
            .ToList();
    }

    public async Task<UserListItemDto?> GetByIdAsync(string id)
    {
        var user = await _userRepository.GetByIdAsync(id);

        if (user is null)
            return null;

        var rolesByUserId = await _userRepository.GetPrimaryRolesAsync(new[] { user.Id });
        return MapUser(user, rolesByUserId);
    }

    private static UserListItemDto MapUser(AppUser user, IReadOnlyDictionary<string, string> rolesByUserId)
    {
        var role = rolesByUserId.TryGetValue(user.Id, out var resolvedRole)
            ? resolvedRole
            : RoleConstants.Member;

        return new UserListItemDto
        {
            Id = user.Id,
            FullName = $"{user.Name} {user.Surname}".Trim(),
            UserName = user.UserName ?? string.Empty,
            Email = user.Email ?? string.Empty,
            Role = role,
            Country = user.Country,
            Phone = user.PhoneNumber,
            Bio = user.Bio,
            AvatarUrl = user.AvatarUrl,
            Status = user.Status.ToString(),
            IsVerified = user.VerificationStatus == UserVerificationStatus.Verified,
            VerificationStatus = user.VerificationStatus.ToString(),
            CreatedAt = user.CreatedAt
        };
    }
}
