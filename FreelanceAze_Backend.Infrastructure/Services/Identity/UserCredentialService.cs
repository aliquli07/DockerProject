using FreelanceAze_Backend.Application.Interfaces.Infrastructure;
using FreelanceAze_Backend.Domain.Entities;
using FreelanceAze_Backend.Persistence.Context;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FreelanceAze_Backend.Infrastructure.Services.Identity;

public class UserCredentialService : IUserCredentialService
{
    private readonly UserManager<AppUser> _userManager;
    private readonly AppDbContext _context;

    public UserCredentialService(UserManager<AppUser> userManager, AppDbContext context)
    {
        _userManager = userManager;
        _context = context;
    }

    public async Task ChangePasswordAsync(string userId, string currentPassword, string newPassword)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
            throw new KeyNotFoundException("User not found.");

        var result = await _userManager.ChangePasswordAsync(user, currentPassword, newPassword);
        if (result.Succeeded)
            return;

        var errors = string.Join(" | ", result.Errors.Select(error => error.Description));
        throw new InvalidOperationException(string.IsNullOrWhiteSpace(errors) ? "Password could not be updated." : errors);
    }

    public async Task ResetPasswordAsync(string userId, string newPassword)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
            throw new KeyNotFoundException("User not found.");

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var result = await _userManager.ResetPasswordAsync(user, token, newPassword);

        if (!result.Succeeded)
        {
            var errors = string.Join(" | ", result.Errors.Select(error => error.Description));
            throw new InvalidOperationException(string.IsNullOrWhiteSpace(errors) ? "Password could not be reset." : errors);
        }

        await _userManager.UpdateSecurityStampAsync(user);
        await RevokeActiveRefreshTokensAsync(user.Id);
    }

    private async Task RevokeActiveRefreshTokensAsync(string userId)
    {
        var activeTokens = await _context.RefreshTokens
            .Where(token => token.UserId == userId && !token.IsRevoked)
            .ToListAsync();

        if (activeTokens.Count == 0)
            return;

        foreach (var token in activeTokens)
        {
            token.IsRevoked = true;
            token.RevokedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();
    }
}
