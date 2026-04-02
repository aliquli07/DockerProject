using System.Text;
using System.Text.Json;
using FreelanceAze_Backend.Application.Interfaces.Notifications;
using FreelanceAze_Backend.Infrastructure.Services.Messaging;
using FreelanceAze_Backend.Infrastructure.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace FreelanceAze_Backend.Infrastructure.Services.Email;

public class RabbitMqQueuedTransactionalEmailSender : ITransactionalEmailSender
{
    private readonly RabbitMqConnectionFactoryProvider _connectionFactoryProvider;
    private readonly ILogger<RabbitMqQueuedTransactionalEmailSender> _logger;
    private readonly RabbitMqSettings _settings;

    public RabbitMqQueuedTransactionalEmailSender(
        RabbitMqConnectionFactoryProvider connectionFactoryProvider,
        IOptions<RabbitMqSettings> rabbitMqOptions,
        ILogger<RabbitMqQueuedTransactionalEmailSender> logger)
    {
        _connectionFactoryProvider = connectionFactoryProvider;
        _logger = logger;
        _settings = rabbitMqOptions.Value;
    }

    public Task SendAsync(string toEmail, string subject, string htmlBody)
    {
        var message = new RabbitMqEmailMessage
        {
            ToEmail = toEmail,
            Subject = subject,
            HtmlBody = htmlBody
        };

        using var connection = _connectionFactoryProvider.Create().CreateConnection();
        using var channel = connection.CreateModel();

        channel.ExchangeDeclare(
            exchange: _settings.ExchangeName,
            type: ExchangeType.Direct,
            durable: true,
            autoDelete: false);

        channel.QueueDeclare(
            queue: _settings.EmailQueueName,
            durable: true,
            exclusive: false,
            autoDelete: false);

        channel.QueueBind(
            queue: _settings.EmailQueueName,
            exchange: _settings.ExchangeName,
            routingKey: _settings.EmailRoutingKey);

        var payload = JsonSerializer.SerializeToUtf8Bytes(message);
        var properties = channel.CreateBasicProperties();
        properties.Persistent = true;
        properties.ContentType = "application/json";

        channel.BasicPublish(
            exchange: _settings.ExchangeName,
            routingKey: _settings.EmailRoutingKey,
            basicProperties: properties,
            body: payload);

        _logger.LogInformation("Queued transactional email for {Email} to RabbitMQ.", toEmail);
        return Task.CompletedTask;
    }
}
