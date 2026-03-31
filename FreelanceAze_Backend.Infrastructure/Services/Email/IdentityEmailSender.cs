using FreelanceAze_Backend.Application.Interfaces.Notifications;
using FreelanceAze_Backend.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace FreelanceAze_Backend.Infrastructure.Services.Email;

public class IdentityEmailSender : IEmailSender<AppUser>
{
    private readonly INotificationService _notificationService;

    public IdentityEmailSender(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    public Task SendConfirmationLinkAsync(AppUser user, string email, string confirmationLink)
    {
        var fullName = $"{user.Name} {user.Surname}".Trim();
        return _notificationService.SendEmailConfirmationAsync(email, fullName, confirmationLink);
    }

    public Task SendPasswordResetLinkAsync(AppUser user, string email, string resetLink)
    {
        var fullName = $"{user.Name} {user.Surname}".Trim();
        return _notificationService.SendPasswordResetLinkAsync(email, fullName, resetLink);
    }

    public Task SendPasswordResetCodeAsync(AppUser user, string email, string resetCode)
    {
        var fullName = $"{user.Name} {user.Surname}".Trim();

        return _notificationService.SendPasswordResetLinkAsync(
            email,
            fullName,
            $"Reset code: {resetCode}");
    }
}