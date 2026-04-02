using FreelanceAze_Backend.Domain.Entities;
using FreelanceAze_Backend.Persistence.Context;
using Microsoft.AspNetCore.Identity;

namespace FreelanceAze_Backend.Api.Extensions;

public static class IdentityRegistration
{
    public static IServiceCollection AddAppIdentity(this IServiceCollection services)
    {
        services.AddIdentity<AppUser, IdentityRole>(options =>
            {
                options.Password.RequireDigit = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequiredLength = 6;
                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();

        return services;
    }
}
