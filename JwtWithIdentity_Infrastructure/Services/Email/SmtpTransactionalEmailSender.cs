using System.Net;
using System.Net.Mail;
using JwtWithIdentity_Application.Interfaces.Notifications;
using JwtWithIdentity_Infrastructure.Settings;
using Microsoft.Extensions.Options;

namespace JwtWithIdentity_Infrastructure.Services.Email;

public class SmtpTransactionalEmailSender : ITransactionalEmailSender
{
    private readonly EmailSettings _emailSettings;

    public SmtpTransactionalEmailSender(IOptions<EmailSettings> emailSettings)
    {
        _emailSettings = emailSettings.Value;
    }

    public async Task SendAsync(string toEmail, string subject, string htmlBody)
    {
        using var message = new MailMessage
        {
            From = new MailAddress(_emailSettings.FromEmail, _emailSettings.FromName),
            Subject = subject,
            Body = htmlBody,
            IsBodyHtml = true
        };

        message.To.Add(toEmail);

        using var client = new SmtpClient(_emailSettings.Host, _emailSettings.Port)
        {
            Credentials = new NetworkCredential(_emailSettings.UserName, _emailSettings.Password),
            EnableSsl = _emailSettings.EnableSsl
        };

        await client.SendMailAsync(message);
    }
}