namespace FreelanceAze_Backend.Infrastructure.Settings;

public class RabbitMqSettings
{
    public bool Enabled { get; set; }
    public string Host { get; set; } = "localhost";
    public int Port { get; set; } = 5672;
    public string UserName { get; set; } = "guest";
    public string Password { get; set; } = "guest";
    public string VirtualHost { get; set; } = "/";
    public string ExchangeName { get; set; } = "freelanceaze.notifications";
    public string EmailQueueName { get; set; } = "freelanceaze.email.dispatch";
    public string EmailRoutingKey { get; set; } = "email.dispatch";
}
