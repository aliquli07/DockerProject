using FreelanceAze_Backend.Infrastructure.Messaging.RabbitMq.Configuration;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace FreelanceAze_Backend.Infrastructure.Messaging.RabbitMq.Connections;

internal sealed class RabbitMqConnectionFactoryProvider
{
    private readonly RabbitMqSettings _settings;

    public RabbitMqConnectionFactoryProvider(IOptions<RabbitMqSettings> rabbitMqOptions)
    {
        _settings = rabbitMqOptions.Value;
    }

    public ConnectionFactory Create()
    {
        return new ConnectionFactory
        {
            HostName = _settings.Host,
            Port = _settings.Port,
            UserName = _settings.UserName,
            Password = _settings.Password,
            VirtualHost = _settings.VirtualHost,
            DispatchConsumersAsync = true
        };
    }
}
