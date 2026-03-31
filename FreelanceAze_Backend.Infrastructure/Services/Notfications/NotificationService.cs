using System.Globalization;
using System.Net;
using FreelanceAze_Backend.Application.Interfaces.Notifications;

namespace FreelanceAze_Backend.Infrastructure.Services.Notifications;

public class NotificationService : INotificationService
{
    private readonly ITransactionalEmailSender _emailSender;

    public NotificationService(ITransactionalEmailSender emailSender)
    {
        _emailSender = emailSender;
    }

    public Task SendEmailConfirmationAsync(string toEmail, string fullName, string confirmationLink)
    {
        var subject = "Confirm your email";
        var body = BuildLayout(
            "Confirm your email",
            $"""
            <p>Hi {Encode(fullName)},</p>
            <p>Welcome to our platform. Please confirm your email address to activate your account.</p>
            <p><a href="{confirmationLink}" style="display:inline-block;padding:12px 20px;background:#111;color:#fff;text-decoration:none;border-radius:8px;">Confirm Email</a></p>
            <p>If you did not create this account, you can ignore this email.</p>
            """);

        return _emailSender.SendAsync(toEmail, subject, body);
    }

    public Task SendPasswordResetCodeAsync(string toEmail, string fullName, string resetCode)
    {
        var subject = "Your password reset code";
        var body = BuildLayout(
            "Reset your password",
            $"""
            <p>Hi {Encode(fullName)},</p>
            <p>Use the verification code below to reset your password securely.</p>
            <div style="margin:20px 0;padding:16px;border:1px dashed #d0d0d0;border-radius:10px;background:#fafafa;text-align:center;">
                <div style="font-size:12px;letter-spacing:.08em;text-transform:uppercase;color:#666;">Verification code</div>
                <div style="margin-top:8px;font-size:18px;font-weight:700;word-break:break-all;font-family:Consolas,'Courier New',monospace;">{Encode(resetCode)}</div>
            </div>
            <p>If you did not request this, you can ignore this email.</p>
            """);

        return _emailSender.SendAsync(toEmail, subject, body);
    }

    public Task SendPasswordResetLinkAsync(string toEmail, string fullName, string resetLink)
    {
        var subject = "Reset your password";
        var body = BuildLayout(
            "Reset your password",
            $"""
            <p>Hi {Encode(fullName)},</p>
            <p>We received a request to reset your password.</p>
            <p><a href="{resetLink}" style="display:inline-block;padding:12px 20px;background:#111;color:#fff;text-decoration:none;border-radius:8px;">Reset Password</a></p>
            <p>If you did not request this, you can ignore this email.</p>
            """);

        return _emailSender.SendAsync(toEmail, subject, body);
    }

    public Task SendPasswordChangedAsync(string toEmail, string fullName, DateTime changedAtUtc)
    {
        var subject = "Your password was changed";
        var body = BuildLayout(
            "Password changed",
            $"""
            <p>Hi {Encode(fullName)},</p>
            <p>Your password was changed successfully.</p>
            <p><strong>Time (UTC):</strong> {changedAtUtc:yyyy-MM-dd HH:mm:ss}</p>
            <p>If this was not you, contact support immediately.</p>
            """);

        return _emailSender.SendAsync(toEmail, subject, body);
    }

    public Task SendLoginAlertAsync(string toEmail, string fullName, string? ipAddress, string? userAgent, DateTime occurredAtUtc)
    {
        var subject = "New login detected";
        var body = BuildLayout(
            "Security alert",
            $"""
            <p>Hi {Encode(fullName)},</p>
            <p>A new login to your account was detected.</p>
            <p><strong>Time (UTC):</strong> {occurredAtUtc:yyyy-MM-dd HH:mm:ss}</p>
            <p><strong>IP Address:</strong> {Encode(ipAddress ?? "Unknown")}</p>
            <p><strong>User Agent:</strong> {Encode(userAgent ?? "Unknown")}</p>
            <p>If this was not you, reset your password immediately.</p>
            """);

        return _emailSender.SendAsync(toEmail, subject, body);
    }

    public Task SendOrderCreatedAsync(string toEmail, string fullName, string orderNumber, decimal amount, string currency)
    {
        var subject = $"Order received - {orderNumber}";
        var body = BuildLayout(
            "Order received",
            $"""
            <p>Hi {Encode(fullName)},</p>
            <p>Your order has been created successfully.</p>
            <p><strong>Order:</strong> {Encode(orderNumber)}</p>
            <p><strong>Amount:</strong> {amount.ToString("0.00", CultureInfo.InvariantCulture)} {Encode(currency)}</p>
            """);

        return _emailSender.SendAsync(toEmail, subject, body);
    }

    public Task SendWithdrawalCreatedAsync(string toEmail, string fullName, decimal amount, string currency, string destination)
    {
        var subject = "Withdrawal request created";
        var body = BuildLayout(
            "Withdrawal request",
            $"""
            <p>Hi {Encode(fullName)},</p>
            <p>Your withdrawal request has been created.</p>
            <p><strong>Amount:</strong> {amount.ToString("0.00", CultureInfo.InvariantCulture)} {Encode(currency)}</p>
            <p><strong>Destination:</strong> {Encode(destination)}</p>
            """);

        return _emailSender.SendAsync(toEmail, subject, body);
    }

    public Task SendWithdrawalCompletedAsync(string toEmail, string fullName, decimal amount, string currency, DateTime completedAtUtc)
    {
        var subject = "Withdrawal completed";
        var body = BuildLayout(
            "Withdrawal completed",
            $"""
            <p>Hi {Encode(fullName)},</p>
            <p>Your withdrawal has been completed successfully.</p>
            <p><strong>Amount:</strong> {amount.ToString("0.00", CultureInfo.InvariantCulture)} {Encode(currency)}</p>
            <p><strong>Completed (UTC):</strong> {completedAtUtc:yyyy-MM-dd HH:mm:ss}</p>
            """);

        return _emailSender.SendAsync(toEmail, subject, body);
    }

    private static string BuildLayout(string title, string content)
    {
        return $"""
        <!DOCTYPE html>
        <html>
        <head>
            <meta charset="utf-8" />
            <title>{Encode(title)}</title>
        </head>
        <body style="margin:0;padding:0;background:#f5f5f5;font-family:Arial,Helvetica,sans-serif;">
            <div style="max-width:640px;margin:30px auto;background:#ffffff;border-radius:12px;overflow:hidden;border:1px solid #e5e5e5;">
                <div style="padding:24px 28px;background:#111;color:#fff;">
                    <h2 style="margin:0;">{Encode(title)}</h2>
                </div>
                <div style="padding:24px 28px;color:#222;line-height:1.7;">
                    {content}
                </div>
                <div style="padding:18px 28px;background:#fafafa;color:#666;font-size:12px;">
                    This is an automated message from the platform.
                </div>
            </div>
        </body>
        </html>
        """;
    }

    private static string Encode(string value) => WebUtility.HtmlEncode(value);
}
