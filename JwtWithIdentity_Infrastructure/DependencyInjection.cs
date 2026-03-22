using JwtWithIdentity_Application.Interfaces.Services.Auth;
using JwtWithIdentity_Infrastructure.Services.Identity;
using JwtWithIdentity_Infrastructure.Services.Security;
using Microsoft.Extensions.DependencyInjection;

namespace JwtWithIdentity_Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IAuthService, AuthService>();

        return services;
    }
}