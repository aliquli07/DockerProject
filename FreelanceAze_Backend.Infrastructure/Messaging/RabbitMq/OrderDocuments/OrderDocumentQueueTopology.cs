using FreelanceAze_Backend.Infrastructure.Messaging.RabbitMq.Configuration;
using RabbitMQ.Client;

namespace FreelanceAze_Backend.Infrastructure.Messaging.RabbitMq.OrderDocuments;

internal static class OrderDocumentQueueTopology
{
    public static void EnsureConfigured(IModel channel, RabbitMqSettings settings)
    {
        channel.ExchangeDeclare(
            exchange: settings.ExchangeName,
            type: ExchangeType.Direct,
            durable: true,
            autoDelete: false);

        channel.QueueDeclare(
            queue: settings.OrderDocumentQueueName,
            durable: true,
            exclusive: false,
            autoDelete: false);

        channel.QueueBind(
            queue: settings.OrderDocumentQueueName,
            exchange: settings.ExchangeName,
            routingKey: settings.OrderDocumentRoutingKey);
    }
}
