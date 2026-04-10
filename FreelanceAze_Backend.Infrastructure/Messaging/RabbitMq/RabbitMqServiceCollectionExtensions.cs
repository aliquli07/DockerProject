using FreelanceAze_Backend.Application.Interfaces.Infrastructure;
using FreelanceAze_Backend.Infrastructure.Messaging.RabbitMq.Configuration;
using FreelanceAze_Backend.Infrastructure.Messaging.RabbitMq.Connections;
using FreelanceAze_Backend.Infrastructure.Messaging.RabbitMq.OrderDocuments;
using FreelanceAze_Backend.Infrastructure.Services.Documents;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace FreelanceAze_Backend.Infrastructure.Messaging.RabbitMq;

internal static class RabbitMqServiceCollectionExtensions
{
    public static IServiceCollection AddOrderDocumentRabbitMqMessaging(
        this IServiceCollection services,
        IConfiguration configuration,
        bool registerConsumer = false)
    {
        services.AddOptions<RabbitMqSettings>()
            .Bind(configuration.GetSection("RabbitMqSettings"))
            .Validate(
                settings => !settings.Enabled ||
                            (!string.IsNullOrWhiteSpace(settings.Host) &&
                             settings.Port > 0 &&
                             !string.IsNullOrWhiteSpace(settings.ExchangeName) &&
                             !string.IsNullOrWhiteSpace(settings.OrderDocumentQueueName) &&
                             !string.IsNullOrWhiteSpace(settings.OrderDocumentRoutingKey)),
                "RabbitMqSettings are incomplete while RabbitMQ is enabled.")
            .ValidateOnStart();
        services.AddSingleton<RabbitMqConnectionFactoryProvider>();

        if (registerConsumer)
        {
            services.AddHostedService<RabbitMqOrderDocumentConsumerHostedService>();
            return services;
        }

        services.AddScoped<InlineOrderDocumentGenerationQueue>();
        services.AddScoped<RabbitMqOrderDocumentGenerationQueue>();
        services.AddScoped<IOrderDocumentGenerationQueue>(serviceProvider =>
        {
            var settings = serviceProvider.GetRequiredService<IOptions<RabbitMqSettings>>().Value;
            return settings.Enabled
                ? serviceProvider.GetRequiredService<RabbitMqOrderDocumentGenerationQueue>()
                : serviceProvider.GetRequiredService<InlineOrderDocumentGenerationQueue>();
        });

        return services;
    }
}
