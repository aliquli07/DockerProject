namespace FreelanceAze_Backend.Infrastructure.Messaging.RabbitMq.Configuration;

public sealed class RabbitMqSettings
{
    public bool Enabled { get; set; }
    public string Host { get; set; } = "localhost";
    public int Port { get; set; } = 5672;
    public string UserName { get; set; } = "guest";
    public string Password { get; set; } = "guest";
    public string VirtualHost { get; set; } = "/";
    public string ExchangeName { get; set; } = "freelanceaze.background";
    public string OrderDocumentQueueName { get; set; } = "freelanceaze.order-document.generate";
    public string OrderDocumentRoutingKey { get; set; } = "order-document.generate";
}
