using FreelanceAze_Backend.Application.Interfaces.Repositories;
using FreelanceAze_Backend.Persistence.Context;
using FreelanceAze_Backend.Persistence.Repositories;
using FreelanceAze_Backend.Persistence.unitofwork;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FreelanceAze_Backend.Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddPersistenceServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("SqlServer"),
                sqlOptions => sqlOptions.EnableRetryOnFailure()));

        services.AddScoped(typeof(IGenericReadRepository<>), typeof(GenericReadRepository<>));
        services.AddScoped(typeof(IGenericWriteRepository<>), typeof(GenericWriteRepository<>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IConversationRepository, ConversationRepository>();
        services.AddScoped<IMarketplaceCatalogRepository, MarketplaceCatalogRepository>();
        services.AddScoped<ISavedTalentRepository, SavedTalentRepository>();
        services.AddScoped<IWalletRepository, WalletRepository>();
        services.AddScoped<IWorkspaceOrderRepository, WorkspaceOrderRepository>();
        services.AddScoped<IWorkspacePortalRepository, WorkspacePortalRepository>();
        services.AddScoped<IProfileRepository, ProfileRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IAppMediaRepository, AppMediaRepository>();
        services.AddScoped<IJobRepository, JobRepository>();
        services.AddScoped<IPricingRepository, PricingRepository>();
        services.AddScoped<ITalentRepository, TalentRepository>();
        services.AddScoped<IVerificationRepository, VerificationRepository>();
        services.AddScoped<IWorkspaceTaskRepository, WorkspaceTaskRepository>();

        return services;
    }
}
