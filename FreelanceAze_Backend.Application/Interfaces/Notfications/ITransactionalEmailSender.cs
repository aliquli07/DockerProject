namespace FreelanceAze_Backend.Application.Interfaces.Notifications;

public interface ITransactionalEmailSender
{
    Task SendAsync(string toEmail, string subject, string htmlBody);
}