using FreelanceAze_Backend.Application.Interfaces.Infrastructure;
using FreelanceAze_Backend.Application.Interfaces.Notifications;
using FreelanceAze_Backend.Application.Interfaces.Services.Audit;
using FreelanceAze_Backend.Application.Interfaces.Services.Auth;
using FreelanceAze_Backend.Domain.Entities;
using FreelanceAze_Backend.Infrastructure.Services.Audit;
using FreelanceAze_Backend.Infrastructure.Services.Email;
using FreelanceAze_Backend.Infrastructure.Services.Identity;
using FreelanceAze_Backend.Infrastructure.Services.Notifications;
using FreelanceAze_Backend.Infrastructure.Services.Security;
using FreelanceAze_Backend.Infrastructure.Services.Workspace;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace FreelanceAze_Backend.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        services.AddSingleton<WorkspaceRealtimeNotifier>();
        services.AddSingleton<IWorkspaceRealtimeNotifier>(provider => provider.GetRequiredService<WorkspaceRealtimeNotifier>());
        services.AddSingleton<IWorkspaceNotificationRealtimeNotifier, WorkspaceNotificationRealtimeNotifier>();

        services.AddScoped<IAuditLogService, AuditLogService>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserCredentialService, UserCredentialService>();

        services.AddScoped<ITransactionalEmailSender, SmtpTransactionalEmailSender>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IEmailSender<AppUser>, IdentityEmailSender>();

        return services;
    }
}
