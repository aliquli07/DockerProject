using System.Text.Json;
using FreelanceAze_Backend.Application.Interfaces.Infrastructure;
using FreelanceAze_Backend.Infrastructure.Messaging.RabbitMq.Configuration;
using FreelanceAze_Backend.Infrastructure.Messaging.RabbitMq.Connections;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace FreelanceAze_Backend.Infrastructure.Messaging.RabbitMq.OrderDocuments;

internal sealed class RabbitMqOrderDocumentGenerationQueue : IOrderDocumentGenerationQueue
{
    private readonly RabbitMqConnectionFactoryProvider _connectionFactoryProvider;
    private readonly ILogger<RabbitMqOrderDocumentGenerationQueue> _logger;
    private readonly RabbitMqSettings _settings;

    public RabbitMqOrderDocumentGenerationQueue(
        RabbitMqConnectionFactoryProvider connectionFactoryProvider,
        IOptions<RabbitMqSettings> rabbitMqOptions,
        ILogger<RabbitMqOrderDocumentGenerationQueue> logger)
    {
        _connectionFactoryProvider = connectionFactoryProvider;
        _logger = logger;
        _settings = rabbitMqOptions.Value;
    }

    public Task EnqueueAsync(Guid proposalId, string initiatedByUserId, CancellationToken cancellationToken = default)
    {
        var message = new OrderDocumentQueueMessage
        {
            ProposalId = proposalId,
            InitiatedByUserId = initiatedByUserId,
            RequestedAtUtc = DateTime.UtcNow
        };

        var payload = JsonSerializer.SerializeToUtf8Bytes(message);
        using var connection = _connectionFactoryProvider.Create().CreateConnection();
        using var channel = connection.CreateModel();

        OrderDocumentQueueTopology.EnsureConfigured(channel, _settings);

        var properties = channel.CreateBasicProperties();
        properties.Persistent = true;
        properties.MessageId = proposalId.ToString("N");
        properties.Type = _settings.OrderDocumentRoutingKey;
        properties.Timestamp = new AmqpTimestamp(DateTimeOffset.UtcNow.ToUnixTimeSeconds());

        channel.BasicPublish(
            exchange: _settings.ExchangeName,
            routingKey: _settings.OrderDocumentRoutingKey,
            basicProperties: properties,
            body: payload);

        _logger.LogInformation("Queued order document generation for proposal {ProposalId}.", proposalId);
        return Task.CompletedTask;
    }
}
