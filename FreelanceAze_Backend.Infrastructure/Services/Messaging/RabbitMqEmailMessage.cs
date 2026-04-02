namespace FreelanceAze_Backend.Infrastructure.Services.Messaging;

internal sealed class RabbitMqEmailMessage
{
    public string ToEmail { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string HtmlBody { get; set; } = string.Empty;
}
