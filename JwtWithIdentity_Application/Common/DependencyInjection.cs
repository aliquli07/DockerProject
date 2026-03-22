using JwtWithIdentity_Application.Interfaces.Services.Categories;
using JwtWithIdentity_Application.Interfaces.Services.Media;
using JwtWithIdentity_Application.Interfaces.Services.Users;
using JwtWithIdentity_Application.Services.Categories;
using JwtWithIdentity_Application.Services.Media;
using JwtWithIdentity_Application.Services.Users;
using Microsoft.Extensions.DependencyInjection;

namespace JwtWithIdentity_Application.Common;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IAppMediaService, AppMediaService>();

        return services;
    }
}