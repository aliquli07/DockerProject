using System.Text.Json;
using FreelanceAze_Backend.Application.Interfaces.Services.Workspace;
using FreelanceAze_Backend.Infrastructure.Settings;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace FreelanceAze_Backend.Infrastructure.Services.Messaging;

internal sealed class RabbitMqOrderDocumentConsumerHostedService : BackgroundService
{
    private readonly RabbitMqConnectionFactoryProvider _connectionFactoryProvider;
    private readonly ILogger<RabbitMqOrderDocumentConsumerHostedService> _logger;
    private readonly RabbitMqSettings _settings;
    private readonly IServiceScopeFactory _scopeFactory;
    private IConnection? _connection;
    private IModel? _channel;

    public RabbitMqOrderDocumentConsumerHostedService(
        RabbitMqConnectionFactoryProvider connectionFactoryProvider,
        IOptions<RabbitMqSettings> rabbitMqOptions,
        IServiceScopeFactory scopeFactory,
        ILogger<RabbitMqOrderDocumentConsumerHostedService> logger)
    {
        _connectionFactoryProvider = connectionFactoryProvider;
        _scopeFactory = scopeFactory;
        _logger = logger;
        _settings = rabbitMqOptions.Value;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_settings.Enabled)
        {
            _logger.LogInformation("RabbitMQ order document consumer is disabled.");
            return Task.CompletedTask;
        }

        _connection = _connectionFactoryProvider.Create().CreateConnection();
        _channel = _connection.CreateModel();

        _channel.ExchangeDeclare(
            exchange: _settings.ExchangeName,
            type: ExchangeType.Direct,
            durable: true,
            autoDelete: false);

        _channel.QueueDeclare(
            queue: _settings.OrderDocumentQueueName,
            durable: true,
            exclusive: false,
            autoDelete: false);

        _channel.QueueBind(
            queue: _settings.OrderDocumentQueueName,
            exchange: _settings.ExchangeName,
            routingKey: _settings.OrderDocumentRoutingKey);

        _channel.BasicQos(0, 1, false);

        var consumer = new AsyncEventingBasicConsumer(_channel);
        consumer.Received += HandleMessageAsync;

        _channel.BasicConsume(
            queue: _settings.OrderDocumentQueueName,
            autoAck: false,
            consumer: consumer);

        _logger.LogInformation("RabbitMQ order document consumer started on queue {Queue}.", _settings.OrderDocumentQueueName);
        return Task.CompletedTask;
    }

    private async Task HandleMessageAsync(object sender, BasicDeliverEventArgs args)
    {
        if (_channel is null)
        {
            return;
        }

        try
        {
            var message = JsonSerializer.Deserialize<RabbitMqOrderDocumentMessage>(args.Body.Span);
            if (message is null || message.ProposalId == Guid.Empty || string.IsNullOrWhiteSpace(message.InitiatedByUserId))
            {
                throw new InvalidOperationException("RabbitMQ order document payload is invalid.");
            }

            using var scope = _scopeFactory.CreateScope();
            var processor = scope.ServiceProvider.GetRequiredService<IWorkspaceOrderDocumentProcessingService>();
            var result = await processor.ProcessOrderDocumentAsync(message.ProposalId, message.InitiatedByUserId);

            _logger.LogInformation(
                "Processed order document job for proposal {ProposalId} with status {Status}.",
                message.ProposalId,
                result.Status);

            _channel.BasicAck(args.DeliveryTag, false);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Failed to process RabbitMQ order document message.");
            _channel.BasicAck(args.DeliveryTag, false);
        }
    }

    public override void Dispose()
    {
        _channel?.Dispose();
        _connection?.Dispose();
        base.Dispose();
    }
}
