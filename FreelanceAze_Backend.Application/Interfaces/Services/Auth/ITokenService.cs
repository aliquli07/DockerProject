using System.Security.Claims;
using FreelanceAze_Backend.Domain.Entities;

namespace FreelanceAze_Backend.Application.Interfaces.Services.Auth;

public interface ITokenService
{
    Task<string> CreateAccessTokenAsync(AppUser user, IList<string> roles);
    string CreateRefreshToken();
    DateTime GetRefreshTokenExpiryDate(bool rememberMe);
    ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
    DateTime GetAccessTokenExpiryDate();
}