using JwtWithIdentity_Application.Interfaces.Repositories;
using JwtWithIdentity_Persistence.Context;
using JwtWithIdentity_Persistence.Repositories;
using JwtWithIdentity_Persistence.unitofwork;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace JwtWithIdentity_Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddPersistenceServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("SqlServer")));

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IConversationRepository, ConversationRepository>();
        services.AddScoped<IProfileRepository, ProfileRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IAppMediaRepository, AppMediaRepository>();
        services.AddScoped<IVerificationRepository, VerificationRepository>();
        services.AddScoped<IWorkspaceTaskRepository, WorkspaceTaskRepository>();

        return services;
    }
}
