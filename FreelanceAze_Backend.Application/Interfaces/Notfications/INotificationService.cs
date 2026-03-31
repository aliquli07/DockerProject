namespace FreelanceAze_Backend.Application.Interfaces.Notifications;

public interface INotificationService
{
    Task SendEmailConfirmationAsync(string toEmail, string fullName, string confirmationLink);
    Task SendPasswordResetCodeAsync(string toEmail, string fullName, string resetCode);
    Task SendPasswordResetLinkAsync(string toEmail, string fullName, string resetLink);
    Task SendPasswordChangedAsync(string toEmail, string fullName, DateTime changedAtUtc);
    Task SendLoginAlertAsync(string toEmail, string fullName, string? ipAddress, string? userAgent, DateTime occurredAtUtc);
    Task SendOrderCreatedAsync(string toEmail, string fullName, string orderNumber, decimal amount, string currency);
    Task SendWithdrawalCreatedAsync(string toEmail, string fullName, decimal amount, string currency, string destination);
    Task SendWithdrawalCompletedAsync(string toEmail, string fullName, decimal amount, string currency, DateTime completedAtUtc);
}
