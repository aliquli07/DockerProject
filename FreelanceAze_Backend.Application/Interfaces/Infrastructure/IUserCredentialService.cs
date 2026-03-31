namespace FreelanceAze_Backend.Application.Interfaces.Infrastructure;

public interface IUserCredentialService
{
    Task ChangePasswordAsync(string userId, string currentPassword, string newPassword);
    Task ResetPasswordAsync(string userId, string newPassword);
}
