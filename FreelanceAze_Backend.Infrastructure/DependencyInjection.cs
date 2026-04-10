using FreelanceAze_Backend.Application.Interfaces.Infrastructure;
using FreelanceAze_Backend.Application.Interfaces.Notifications;
using FreelanceAze_Backend.Application.Interfaces.Services.Audit;
using FreelanceAze_Backend.Application.Interfaces.Services.Auth;
using FreelanceAze_Backend.Application.Interfaces.Services.Workspace;
using FreelanceAze_Backend.Domain.Entities;
using FreelanceAze_Backend.Infrastructure.Messaging.RabbitMq;
using FreelanceAze_Backend.Infrastructure.Services.Audit;
using FreelanceAze_Backend.Infrastructure.Services.Documents;
using FreelanceAze_Backend.Infrastructure.Services.Email;
using FreelanceAze_Backend.Infrastructure.Services.Payments;
using FreelanceAze_Backend.Infrastructure.Services.Identity;
using FreelanceAze_Backend.Infrastructure.Services.Notifications;
using FreelanceAze_Backend.Infrastructure.Services.Security;
using FreelanceAze_Backend.Infrastructure.Services.Workspace;
using FreelanceAze_Backend.Infrastructure.Settings;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;

namespace FreelanceAze_Backend.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddWorkspaceRealtimeInfrastructure();
        services.AddIdentityInfrastructure();
        services.AddEmailInfrastructure(configuration);
        services.AddPdfGenerationInfrastructure(configuration);
        services.AddPaymentInfrastructure(configuration);
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IEmailSender<AppUser>, IdentityEmailSender>();

        return services;
    }

    public static IServiceCollection AddPdfWorkerInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddPdfGenerationInfrastructure(configuration, registerQueueConsumer: true);
        return services;
    }

    private static IServiceCollection AddWorkspaceRealtimeInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<WorkspaceRealtimeNotifier>();
        services.AddSingleton<IWorkspaceRealtimeNotifier>(provider => provider.GetRequiredService<WorkspaceRealtimeNotifier>());
        services.AddSingleton<IWorkspaceNotificationRealtimeNotifier, WorkspaceNotificationRealtimeNotifier>();

        return services;
    }

    private static IServiceCollection AddIdentityInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<IAuditLogService, AuditLogService>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserCredentialService, UserCredentialService>();

        return services;
    }

    private static IServiceCollection AddEmailInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddOptions<EmailSettings>()
            .Bind(configuration.GetSection("EmailSettings"))
            .ValidateDataAnnotations()
            .ValidateOnStart();
        services.AddTransient<SmtpTransactionalEmailSender>();
        services.AddScoped<ITransactionalEmailSender, SmtpTransactionalEmailSender>();

        return services;
    }

    private static IServiceCollection AddPdfGenerationInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        bool registerQueueConsumer = false)
    {
        services.AddOptions<OrderDocumentWorkerSettings>()
            .Bind(configuration.GetSection("OrderDocumentWorkerSettings"))
            .ValidateDataAnnotations()
            .Validate(
                settings => !registerQueueConsumer || Uri.TryCreate(settings.ApiBaseUrl, UriKind.Absolute, out _),
                "OrderDocumentWorkerSettings:ApiBaseUrl must be an absolute URL for the PDF worker.")
            .ValidateOnStart();
        services.AddSingleton<IOrderPdfGenerator, JsonTemplateOrderPdfGenerator>();
        services.AddOrderDocumentRabbitMqMessaging(configuration, registerQueueConsumer);

        if (registerQueueConsumer)
        {
            services.AddHttpClient<OrderDocumentWorkerApiClient>((serviceProvider, client) =>
            {
                var settings = serviceProvider.GetRequiredService<IOptions<OrderDocumentWorkerSettings>>().Value;
                client.BaseAddress = new Uri(settings.ApiBaseUrl);
                client.Timeout = TimeSpan.FromSeconds(settings.HttpTimeoutSeconds <= 0 ? 60 : settings.HttpTimeoutSeconds);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Add(OrderDocumentWorkerSettings.HeaderName, settings.InternalToken);
            });
            services.AddScoped<OrderDocumentWorkerJobProcessor>();
        }

        return services;
    }

    private static IServiceCollection AddPaymentInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<PaymentGatewaySettings>()
            .Bind(configuration.GetSection("PaymentGatewaySettings"))
            .ValidateDataAnnotations()
            .ValidateOnStart();
        services.AddScoped<IWalletTopUpPaymentGateway, SandboxWalletTopUpPaymentGateway>();

        return services;
    }
}
