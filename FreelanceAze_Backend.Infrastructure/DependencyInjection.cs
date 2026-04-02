using FreelanceAze_Backend.Application.Interfaces.Infrastructure;
using FreelanceAze_Backend.Application.Interfaces.Notifications;
using FreelanceAze_Backend.Application.Interfaces.Services.Audit;
using FreelanceAze_Backend.Application.Interfaces.Services.Auth;
using FreelanceAze_Backend.Domain.Entities;
using FreelanceAze_Backend.Infrastructure.Services.Audit;
using FreelanceAze_Backend.Infrastructure.Services.Email;
using FreelanceAze_Backend.Infrastructure.Services.Messaging;
using FreelanceAze_Backend.Infrastructure.Services.Identity;
using FreelanceAze_Backend.Infrastructure.Services.Notifications;
using FreelanceAze_Backend.Infrastructure.Services.Security;
using FreelanceAze_Backend.Infrastructure.Services.Workspace;
using FreelanceAze_Backend.Infrastructure.Settings;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace FreelanceAze_Backend.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddWorkspaceRealtimeInfrastructure();
        services.AddIdentityInfrastructure();
        services.AddEmailDispatchInfrastructure(configuration);
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IEmailSender<AppUser>, IdentityEmailSender>();

        return services;
    }

    public static IServiceCollection AddEmailWorkerInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddEmailDispatchInfrastructure(configuration, registerQueueConsumer: true);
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

    private static IServiceCollection AddEmailDispatchInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        bool registerQueueConsumer = false)
    {
        services.Configure<EmailSettings>(configuration.GetSection("EmailSettings"));
        services.Configure<RabbitMqSettings>(configuration.GetSection("RabbitMqSettings"));
        services.AddSingleton<RabbitMqConnectionFactoryProvider>();
        services.AddTransient<SmtpTransactionalEmailSender>();
        services.AddScoped<RabbitMqQueuedTransactionalEmailSender>();
        services.AddScoped<ITransactionalEmailSender>(provider =>
        {
            var rabbitMqSettings = provider.GetRequiredService<IOptions<RabbitMqSettings>>().Value;
            return rabbitMqSettings.Enabled
                ? provider.GetRequiredService<RabbitMqQueuedTransactionalEmailSender>()
                : provider.GetRequiredService<SmtpTransactionalEmailSender>();
        });

        if (registerQueueConsumer)
        {
            services.AddHostedService<RabbitMqEmailConsumerHostedService>();
        }

        return services;
    }
}
