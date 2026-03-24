using JwtWithIdentity_Application.Interfaces.Services.Categories;
using JwtWithIdentity_Application.Interfaces.Services.Media;
using JwtWithIdentity_Application.Interfaces.Services.Profile;
using JwtWithIdentity_Application.Interfaces.Services.Users;
using JwtWithIdentity_Application.Interfaces.Services.Verification;
using JwtWithIdentity_Application.Interfaces.Services.Workspace;
using JwtWithIdentity_Application.Services.Categories;
using JwtWithIdentity_Application.Services.Media;
using JwtWithIdentity_Application.Services.Profile;
using JwtWithIdentity_Application.Services.Users;
using JwtWithIdentity_Application.Services.Verification;
using JwtWithIdentity_Application.Services.Workspace;
using Microsoft.Extensions.DependencyInjection;

namespace JwtWithIdentity_Application.Common;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IAppMediaService, AppMediaService>();
        services.AddScoped<IProfileService, ProfileService>();
        services.AddScoped<IVerificationService, VerificationService>();
        services.AddScoped<IWorkspaceMessageService, WorkspaceMessageService>();
        services.AddScoped<IWorkspaceTaskService, WorkspaceTaskService>();

        return services;
    }
}
