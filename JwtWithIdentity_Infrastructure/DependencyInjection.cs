using JwtWithIdentity_Application.Interfaces.Infrastructure;
using JwtWithIdentity_Application.Interfaces.Notifications;
using JwtWithIdentity_Application.Interfaces.Services.Auth;
using JwtWithIdentity_Domain.Entities;
using JwtWithIdentity_Infrastructure.Services.Email;
using JwtWithIdentity_Infrastructure.Services.Identity;
using JwtWithIdentity_Infrastructure.Services.Notifications;
using JwtWithIdentity_Infrastructure.Services.Security;
using JwtWithIdentity_Infrastructure.Services.Workspace;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace JwtWithIdentity_Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        services.AddSingleton<WorkspaceRealtimeNotifier>();
        services.AddSingleton<IWorkspaceRealtimeNotifier>(provider => provider.GetRequiredService<WorkspaceRealtimeNotifier>());

        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IAuthService, AuthService>();

        services.AddScoped<ITransactionalEmailSender, SmtpTransactionalEmailSender>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IEmailSender<AppUser>, IdentityEmailSender>();

        return services;
    }
}
