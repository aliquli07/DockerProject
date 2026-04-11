using FreelanceAze_Backend.Application.Interfaces.Infrastructure;
using FreelanceAze_Backend.Application.Interfaces.Notifications;
using FreelanceAze_Backend.Application.Interfaces.Services.Audit;
using FreelanceAze_Backend.Application.Interfaces.Services.Auth;
using FreelanceAze_Backend.Domain.Entities;
using FreelanceAze_Backend.Infrastructure.Settings;
using FreelanceAze_Backend.Infrastructure.Services.Audit;
using FreelanceAze_Backend.Infrastructure.Services.Email;
using FreelanceAze_Backend.Infrastructure.Services.Identity;
using FreelanceAze_Backend.Infrastructure.Services.Notifications;
using FreelanceAze_Backend.Infrastructure.Services.Payments;
using FreelanceAze_Backend.Infrastructure.Services.Security;
using FreelanceAze_Backend.Infrastructure.Services.Workspace;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FreelanceAze_Backend.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddWorkspaceRealtimeInfrastructure();
        services.AddIdentityInfrastructure();
        services.AddEmailInfrastructure(configuration);
        services.AddPaymentInfrastructure(configuration);
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IEmailSender<AppUser>, IdentityEmailSender>();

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
