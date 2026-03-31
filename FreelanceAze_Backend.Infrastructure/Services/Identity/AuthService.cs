using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using FreelanceAze_Backend.Application.Common.Constants;
using FreelanceAze_Backend.Application.Common.ReferenceData;
using FreelanceAze_Backend.Application.DTOs.Auth;
using FreelanceAze_Backend.Application.Interfaces.Notifications;
using FreelanceAze_Backend.Application.Interfaces.Services.Auth;
using FreelanceAze_Backend.Domain.Entities;
using FreelanceAze_Backend.Domain.Enums;
using FreelanceAze_Backend.Persistence.Context;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;

namespace FreelanceAze_Backend.Infrastructure.Services.Identity;

public class AuthService : IAuthService
{
    private readonly INotificationService _notificationService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly UserManager<AppUser> _userManager;
    private readonly SignInManager<AppUser> _signInManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly ITokenService _tokenService;
    private readonly AppDbContext _context;

    public AuthService(
        UserManager<AppUser> userManager,
        SignInManager<AppUser> signInManager,
        RoleManager<IdentityRole> roleManager,
        ITokenService tokenService,
        AppDbContext context,
        INotificationService notificationService,
        IHttpContextAccessor httpContextAccessor)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _roleManager = roleManager;
        _tokenService = tokenService;
        _context = context;
        _notificationService = notificationService;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request)
    {
        if (request.Password != request.ConfirmPassword)
            throw new InvalidOperationException("Password and ConfirmPassword do not match.");

        var existingByEmail = await _userManager.FindByEmailAsync(request.Email);
        if (existingByEmail is not null)
            throw new InvalidOperationException("Email already exists.");

        var existingByUserName = await _userManager.FindByNameAsync(request.UserName);
        if (existingByUserName is not null)
            throw new InvalidOperationException("Username already exists.");

        var user = new AppUser
        {
            Name = request.Name.Trim(),
            Surname = request.Surname.Trim(),
            UserName = request.UserName.Trim(),
            Email = request.Email.Trim(),
            PhoneNumber = CountryPhoneCatalog.NormalizePhoneNumber(request.Country, request.PhoneNumber),
            Country = request.Country?.Trim(),
            Status = UserStatus.Active,
            CreatedAt = DateTime.UtcNow
        };

        var createResult = await _userManager.CreateAsync(user, request.Password);

        if (!createResult.Succeeded)
        {
            var errors = string.Join(" | ", createResult.Errors.Select(x => x.Description));
            throw new InvalidOperationException(errors);
        }

        var role = await ResolveDefaultUserRoleAsync();
        var existingRoles = await _userManager.GetRolesAsync(user);

        if (existingRoles.Count > 0)
        {
            var removeRolesResult = await _userManager.RemoveFromRolesAsync(user, existingRoles);

            if (!removeRolesResult.Succeeded)
            {
                var errors = string.Join(" | ", removeRolesResult.Errors.Select(x => x.Description));
                throw new InvalidOperationException(errors);
            }
        }

        var addToRoleResult = await _userManager.AddToRoleAsync(user, role);

        if (!addToRoleResult.Succeeded)
        {
            var errors = string.Join(" | ", addToRoleResult.Errors.Select(x => x.Description));
            throw new InvalidOperationException(errors);
        }

        var roles = await _userManager.GetRolesAsync(user);

        if (roles.Any(RoleConstants.IsAdmin))
            throw new InvalidOperationException("New registrations cannot receive admin access.");

        var accessToken = await _tokenService.CreateAccessTokenAsync(user, roles);
        var refreshTokenValue = _tokenService.CreateRefreshToken();
        var refreshTokenExpiresAt = _tokenService.GetRefreshTokenExpiryDate(false);
        var accessTokenExpiresAt = _tokenService.GetAccessTokenExpiryDate();

        var refreshToken = new RefreshToken
        {
            UserId = user.Id,
            Token = refreshTokenValue,
            ExpiresAt = refreshTokenExpiresAt
        };

        _context.RefreshTokens.Add(refreshToken);
        await _context.SaveChangesAsync();

        return new AuthResponseDto
        {
            AccessToken = accessToken,
            AccessTokenExpiresAt = accessTokenExpiresAt,
            RefreshToken = refreshTokenValue,
            RefreshTokenExpiresAt = refreshTokenExpiresAt,
            User = MapToSession(user, roles)
        };
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request)
    {
        AppUser? user;

        if (request.EmailOrUserName.Contains('@'))
        {
            user = await _userManager.FindByEmailAsync(request.EmailOrUserName);
        }
        else
        {
            user = await _userManager.FindByNameAsync(request.EmailOrUserName);
        }

        if (user is null)
            throw new InvalidOperationException("Invalid credentials.");

        if (user.Status == UserStatus.Blocked)
            throw new InvalidOperationException("User is blocked.");

        if (user.Status == UserStatus.Pending)
            throw new InvalidOperationException("User is pending approval.");

        var passwordResult = await _signInManager.CheckPasswordSignInAsync(
            user,
            request.Password,
            lockoutOnFailure: false);

        if (!passwordResult.Succeeded)
            throw new InvalidOperationException("Invalid credentials.");

        var roles = await _userManager.GetRolesAsync(user);

        var accessToken = await _tokenService.CreateAccessTokenAsync(user, roles);
        var refreshTokenValue = _tokenService.CreateRefreshToken();
        var refreshTokenExpiresAt = _tokenService.GetRefreshTokenExpiryDate(request.RememberMe);
        var accessTokenExpiresAt = _tokenService.GetAccessTokenExpiryDate();

        var refreshToken = new RefreshToken
        {
            UserId = user.Id,
            Token = refreshTokenValue,
            ExpiresAt = refreshTokenExpiresAt
        };

        _context.RefreshTokens.Add(refreshToken);
        await _context.SaveChangesAsync();

        if (!string.IsNullOrWhiteSpace(user.Email))
        {
            try
            {
                var ipAddress = _httpContextAccessor.HttpContext?.Connection?.RemoteIpAddress?.ToString();
                var userAgent = _httpContextAccessor.HttpContext?.Request.Headers["User-Agent"].ToString();

                await _notificationService.SendLoginAlertAsync(
                    user.Email,
                    $"{user.Name} {user.Surname}".Trim(),
                    ipAddress,
                    userAgent,
                    DateTime.UtcNow);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }

        return new AuthResponseDto
        {
            AccessToken = accessToken,
            AccessTokenExpiresAt = accessTokenExpiresAt,
            RefreshToken = refreshTokenValue,
            RefreshTokenExpiresAt = refreshTokenExpiresAt,
            User = MapToSession(user, roles)
        };
    }

    public async Task<ForgotPasswordResponseDto> ForgotPasswordAsync(ForgotPasswordRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Email))
            throw new InvalidOperationException("Email is required.");

        var normalizedEmail = request.Email.Trim();
        var successMessage = "If an account exists for this email, a verification code has been sent.";
        var user = await _userManager.FindByEmailAsync(normalizedEmail);

        if (user is not null && !string.IsNullOrWhiteSpace(user.Email))
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var fullName = $"{user.Name} {user.Surname}".Trim();
            var fourDigitCode = await CreatePasswordResetCodeAsync(user, normalizedEmail, token);

            await _notificationService.SendPasswordResetCodeAsync(user.Email, fullName, fourDigitCode);
        }

        return new ForgotPasswordResponseDto
        {
            Email = normalizedEmail,
            Message = successMessage
        };
    }

    public async Task<ResetPasswordResponseDto> ResetPasswordAsync(ResetPasswordRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Email))
            throw new InvalidOperationException("Email is required.");

        if (string.IsNullOrWhiteSpace(request.Code))
            throw new InvalidOperationException("Verification code is required.");

        if (string.IsNullOrWhiteSpace(request.Password))
            throw new InvalidOperationException("Password is required.");

        if (request.Password != request.ConfirmPassword)
            throw new InvalidOperationException("Password and ConfirmPassword do not match.");

        var user = await _userManager.FindByEmailAsync(request.Email.Trim());
        if (user is null)
            throw new InvalidOperationException("Invalid email or verification code.");

        var passwordResetCode = await _context.PasswordResetCodes
            .Where(x => x.UserId == user.Id &&
                        x.Email == request.Email.Trim() &&
                        x.Code == request.Code.Trim() &&
                        !x.IsUsed &&
                        x.ExpiresAt > DateTime.UtcNow)
            .OrderByDescending(x => x.CreatedAt)
            .FirstOrDefaultAsync();

        if (passwordResetCode is null)
        {
            throw new InvalidOperationException("Invalid email or verification code.");
        }

        var resetResult = await _userManager.ResetPasswordAsync(user, passwordResetCode.ResetToken, request.Password);

        if (!resetResult.Succeeded)
        {
            var errors = string.Join(" | ", resetResult.Errors.Select(x => x.Description));
            throw new InvalidOperationException(errors);
        }

        passwordResetCode.IsUsed = true;
        passwordResetCode.UsedAt = DateTime.UtcNow;

        var siblingCodes = await _context.PasswordResetCodes
            .Where(x => x.UserId == user.Id && !x.IsUsed)
            .ToListAsync();

        foreach (var item in siblingCodes)
        {
            item.IsUsed = true;
            item.UsedAt = DateTime.UtcNow;
        }

        await _userManager.UpdateSecurityStampAsync(user);
        await RevokeActiveRefreshTokensAsync(user.Id);

        if (!string.IsNullOrWhiteSpace(user.Email))
        {
            var fullName = $"{user.Name} {user.Surname}".Trim();
            await _notificationService.SendPasswordChangedAsync(user.Email, fullName, DateTime.UtcNow);
        }

        return new ResetPasswordResponseDto
        {
            Message = "Password reset completed successfully."
        };
    }

    public async Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenRequestDto request)
    {
        var principal = _tokenService.GetPrincipalFromExpiredToken(request.AccessToken);
        if (principal is null)
            throw new InvalidOperationException("Invalid access token.");

        var userId = principal.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
            throw new InvalidOperationException("Invalid token principal.");

        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
            throw new InvalidOperationException("User not found.");

        var storedRefreshToken = await _context.RefreshTokens
            .FirstOrDefaultAsync(x => x.Token == request.RefreshToken && x.UserId == userId);

        if (storedRefreshToken is null)
            throw new InvalidOperationException("Refresh token not found.");

        if (storedRefreshToken.IsRevoked)
            throw new InvalidOperationException("Refresh token is revoked.");

        if (storedRefreshToken.ExpiresAt <= DateTime.UtcNow)
            throw new InvalidOperationException("Refresh token has expired.");

        storedRefreshToken.IsRevoked = true;
        storedRefreshToken.RevokedAt = DateTime.UtcNow;

        var roles = await _userManager.GetRolesAsync(user);

        var newAccessToken = await _tokenService.CreateAccessTokenAsync(user, roles);
        var newAccessTokenExpiresAt = _tokenService.GetAccessTokenExpiryDate();

        var newRefreshTokenValue = _tokenService.CreateRefreshToken();
        var newRefreshTokenExpiresAt = _tokenService.GetRefreshTokenExpiryDate(false);

        var newRefreshToken = new RefreshToken
        {
            UserId = user.Id,
            Token = newRefreshTokenValue,
            ExpiresAt = newRefreshTokenExpiresAt
        };

        _context.RefreshTokens.Add(newRefreshToken);
        await _context.SaveChangesAsync();

        return new AuthResponseDto
        {
            AccessToken = newAccessToken,
            AccessTokenExpiresAt = newAccessTokenExpiresAt,
            RefreshToken = newRefreshTokenValue,
            RefreshTokenExpiresAt = newRefreshTokenExpiresAt,
            User = MapToSession(user, roles)
        };
    }

    public async Task LogoutAsync(LogoutRequestDto request)
    {
        var storedRefreshToken = await _context.RefreshTokens
            .FirstOrDefaultAsync(x => x.Token == request.RefreshToken);

        if (storedRefreshToken is null)
            return;

        storedRefreshToken.IsRevoked = true;
        storedRefreshToken.RevokedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
    }

    public async Task<UserSessionDto> GetCurrentUserAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
            throw new InvalidOperationException("User not found.");

        var roles = await _userManager.GetRolesAsync(user);
        return MapToSession(user, roles);
    }

    private static UserSessionDto MapToSession(AppUser user, IList<string> roles)
    {
        var normalizedRoles = RoleConstants.NormalizeRoleList(roles);

        return new UserSessionDto
        {
            Id = user.Id,
            Name = user.Name,
            Surname = user.Surname,
            FullName = $"{user.Name} {user.Surname}".Trim(),
            UserName = user.UserName ?? string.Empty,
            Email = user.Email ?? string.Empty,
            AvatarUrl = user.AvatarUrl,
            Country = user.Country,
            Status = user.Status.ToString(),
            IsVerified = user.VerificationStatus == UserVerificationStatus.Verified,
            VerificationStatus = user.VerificationStatus.ToString(),
            Roles = normalizedRoles
        };
    }
    private async Task RevokeActiveRefreshTokensAsync(string userId)
    {
        var activeTokens = await _context.RefreshTokens
            .Where(x => x.UserId == userId && !x.IsRevoked)
            .ToListAsync();

        if (!activeTokens.Any())
            return;

        foreach (var token in activeTokens)
        {
            token.IsRevoked = true;
            token.RevokedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();
    }

    private async Task<string> ResolveDefaultUserRoleAsync()
    {
        if (await _roleManager.RoleExistsAsync(RoleConstants.Client))
            return RoleConstants.Client;

        throw new InvalidOperationException("Default client role does not exist.");
    }

    private async Task<string> CreatePasswordResetCodeAsync(AppUser user, string email, string resetToken)
    {
        var activeCodes = await _context.PasswordResetCodes
            .Where(x => x.UserId == user.Id && !x.IsUsed)
            .ToListAsync();

        foreach (var item in activeCodes)
        {
            item.IsUsed = true;
            item.UsedAt = DateTime.UtcNow;
        }

        var code = await GenerateUniqueFourDigitCodeAsync(email);
        var passwordResetCode = new PasswordResetCode
        {
            UserId = user.Id,
            Email = email,
            Code = code,
            ResetToken = resetToken,
            ExpiresAt = DateTime.UtcNow.AddMinutes(15),
            IsUsed = false
        };

        _context.PasswordResetCodes.Add(passwordResetCode);
        await _context.SaveChangesAsync();

        return code;
    }

    private async Task<string> GenerateUniqueFourDigitCodeAsync(string email)
    {
        for (var attempt = 0; attempt < 20; attempt++)
        {
            var code = RandomNumberGenerator.GetInt32(0, 10000).ToString("D4");
            var exists = await _context.PasswordResetCodes.AnyAsync(x =>
                x.Email == email &&
                x.Code == code &&
                !x.IsUsed &&
                x.ExpiresAt > DateTime.UtcNow);

            if (!exists)
            {
                return code;
            }
        }

        throw new InvalidOperationException("Unable to generate verification code right now.");
    }
}
