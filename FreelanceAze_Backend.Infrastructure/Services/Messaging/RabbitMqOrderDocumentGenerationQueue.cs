using System.Text.Json;
using FreelanceAze_Backend.Application.Interfaces.Infrastructure;
using FreelanceAze_Backend.Application.Interfaces.Services.Workspace;
using FreelanceAze_Backend.Infrastructure.Settings;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace FreelanceAze_Backend.Infrastructure.Services.Messaging;

internal sealed class RabbitMqOrderDocumentGenerationQueue : IOrderDocumentGenerationQueue
{
    private readonly RabbitMqConnectionFactoryProvider _connectionFactoryProvider;
    private readonly ILogger<RabbitMqOrderDocumentGenerationQueue> _logger;
    private readonly RabbitMqSettings _settings;
    private readonly IServiceScopeFactory _scopeFactory;

    public RabbitMqOrderDocumentGenerationQueue(
        RabbitMqConnectionFactoryProvider connectionFactoryProvider,
        IOptions<RabbitMqSettings> rabbitMqOptions,
        IServiceScopeFactory scopeFactory,
        ILogger<RabbitMqOrderDocumentGenerationQueue> logger)
    {
        _connectionFactoryProvider = connectionFactoryProvider;
        _scopeFactory = scopeFactory;
        _logger = logger;
        _settings = rabbitMqOptions.Value;
    }

    public async Task EnqueueAsync(Guid proposalId, string initiatedByUserId, CancellationToken cancellationToken = default)
    {
        if (!_settings.Enabled)
        {
            using var scope = _scopeFactory.CreateScope();
            var processor = scope.ServiceProvider.GetRequiredService<IWorkspaceOrderDocumentProcessingService>();
            await processor.ProcessOrderDocumentAsync(proposalId, initiatedByUserId, cancellationToken);
            return;
        }

        var message = new RabbitMqOrderDocumentMessage
        {
            ProposalId = proposalId,
            InitiatedByUserId = initiatedByUserId,
            RequestedAtUtc = DateTime.UtcNow
        };

        var payload = JsonSerializer.SerializeToUtf8Bytes(message);
        using var connection = _connectionFactoryProvider.Create().CreateConnection();
        using var channel = connection.CreateModel();

        channel.ExchangeDeclare(
            exchange: _settings.ExchangeName,
            type: ExchangeType.Direct,
            durable: true,
            autoDelete: false);

        channel.QueueDeclare(
            queue: _settings.OrderDocumentQueueName,
            durable: true,
            exclusive: false,
            autoDelete: false);

        channel.QueueBind(
            queue: _settings.OrderDocumentQueueName,
            exchange: _settings.ExchangeName,
            routingKey: _settings.OrderDocumentRoutingKey);

        var properties = channel.CreateBasicProperties();
        properties.Persistent = true;
        properties.MessageId = $"{proposalId:N}";
        properties.Type = _settings.OrderDocumentRoutingKey;
        properties.Timestamp = new AmqpTimestamp(DateTimeOffset.UtcNow.ToUnixTimeSeconds());

        channel.BasicPublish(
            exchange: _settings.ExchangeName,
            routingKey: _settings.OrderDocumentRoutingKey,
            basicProperties: properties,
            body: payload);

        _logger.LogInformation("Queued order document generation for proposal {ProposalId}.", proposalId);
    }
}
