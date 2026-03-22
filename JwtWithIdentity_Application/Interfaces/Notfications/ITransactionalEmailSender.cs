namespace JwtWithIdentity_Application.Interfaces.Notifications;

public interface ITransactionalEmailSender
{
    Task SendAsync(string toEmail, string subject, string htmlBody);
}