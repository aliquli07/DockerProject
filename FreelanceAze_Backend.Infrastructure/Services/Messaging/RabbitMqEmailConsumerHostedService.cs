using System.Text;
using System.Text.Json;
using FreelanceAze_Backend.Infrastructure.Services.Email;
using FreelanceAze_Backend.Infrastructure.Settings;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace FreelanceAze_Backend.Infrastructure.Services.Messaging;

internal sealed class RabbitMqEmailConsumerHostedService : BackgroundService
{
    private readonly RabbitMqConnectionFactoryProvider _connectionFactoryProvider;
    private readonly ILogger<RabbitMqEmailConsumerHostedService> _logger;
    private readonly RabbitMqSettings _settings;
    private readonly IServiceScopeFactory _scopeFactory;
    private IConnection? _connection;
    private IModel? _channel;

    public RabbitMqEmailConsumerHostedService(
        RabbitMqConnectionFactoryProvider connectionFactoryProvider,
        IOptions<RabbitMqSettings> rabbitMqOptions,
        IServiceScopeFactory scopeFactory,
        ILogger<RabbitMqEmailConsumerHostedService> logger)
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
            _logger.LogInformation("RabbitMQ email consumer is disabled.");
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
            queue: _settings.EmailQueueName,
            durable: true,
            exclusive: false,
            autoDelete: false);

        _channel.QueueBind(
            queue: _settings.EmailQueueName,
            exchange: _settings.ExchangeName,
            routingKey: _settings.EmailRoutingKey);

        _channel.BasicQos(0, 1, false);

        var consumer = new AsyncEventingBasicConsumer(_channel);
        consumer.Received += HandleMessageAsync;

        _channel.BasicConsume(
            queue: _settings.EmailQueueName,
            autoAck: false,
            consumer: consumer);

        _logger.LogInformation("RabbitMQ email consumer started on queue {Queue}.", _settings.EmailQueueName);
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
            var message = JsonSerializer.Deserialize<RabbitMqEmailMessage>(args.Body.Span);
            if (message is null)
            {
                throw new InvalidOperationException("RabbitMQ email payload is invalid.");
            }

            using var scope = _scopeFactory.CreateScope();
            var smtpSender = scope.ServiceProvider.GetRequiredService<SmtpTransactionalEmailSender>();
            await smtpSender.SendAsync(message.ToEmail, message.Subject, message.HtmlBody);

            _channel.BasicAck(args.DeliveryTag, false);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Failed to process RabbitMQ email message.");
            _channel.BasicNack(args.DeliveryTag, false, true);
        }
    }

    public override void Dispose()
    {
        _channel?.Dispose();
        _connection?.Dispose();
        base.Dispose();
    }
}
