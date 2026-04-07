using FreelanceAze_Backend.Application.Interfaces.Services.Categories;
using FreelanceAze_Backend.Application.Interfaces.Services.Jobs;
using FreelanceAze_Backend.Application.Interfaces.Services.Media;
using FreelanceAze_Backend.Application.Interfaces.Services.Marketplace;
using FreelanceAze_Backend.Application.Interfaces.Services.Pricing;
using FreelanceAze_Backend.Application.Interfaces.Services.Profile;
using FreelanceAze_Backend.Application.Interfaces.Services.ReferenceData;
using FreelanceAze_Backend.Application.Interfaces.Services.Talent;
using FreelanceAze_Backend.Application.Interfaces.Services.Users;
using FreelanceAze_Backend.Application.Interfaces.Services.Verification;
using FreelanceAze_Backend.Application.Interfaces.Services.Workspace;
using FreelanceAze_Backend.Application.Services.Categories;
using FreelanceAze_Backend.Application.Services.Jobs;
using FreelanceAze_Backend.Application.Services.Media;
using FreelanceAze_Backend.Application.Services.Marketplace;
using FreelanceAze_Backend.Application.Services.Pricing;
using FreelanceAze_Backend.Application.Services.Profile;
using FreelanceAze_Backend.Application.Services.ReferenceData;
using FreelanceAze_Backend.Application.Services.Talent;
using FreelanceAze_Backend.Application.Services.Users;
using FreelanceAze_Backend.Application.Services.Verification;
using FreelanceAze_Backend.Application.Services.Workspace;
using Microsoft.Extensions.DependencyInjection;

namespace FreelanceAze_Backend.Application.Common;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IJobService, JobService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IAppMediaService, AppMediaService>();
        services.AddScoped<MarketplaceContentQueryService>();
        services.AddScoped<MarketplaceTaskDetailService>();
        services.AddScoped<MarketplaceTaskInteractionService>();
        services.AddScoped<IMarketplaceContentService, MarketplaceContentService>();
        services.AddScoped<IPricingService, PricingService>();
        services.AddScoped<IProfileService, ProfileService>();
        services.AddScoped<IReferenceDataService, ReferenceDataService>();
        services.AddScoped<ITalentService, TalentService>();
        services.AddScoped<IVerificationService, VerificationService>();
        services.AddScoped<IWorkspaceMessageService, WorkspaceMessageService>();
        services.AddScoped<IWorkspaceOrderDocumentService, WorkspaceOrderDocumentService>();
        services.AddScoped<IWorkspaceOrderDocumentProcessingService, WorkspaceOrderDocumentService>();
        services.AddScoped<IWorkspaceOrderDocumentWorkerService, WorkspaceOrderDocumentService>();
        services.AddScoped<IWorkspacePortalService, WorkspacePortalService>();
        services.AddScoped<IWorkspaceSubscriptionService, WorkspaceSubscriptionService>();
        services.AddScoped<IWorkspaceTaskService, WorkspaceTaskService>();
        services.AddScoped<IWorkspaceWalletTopUpService, WorkspaceWalletTopUpService>();

        return services;
    }
}
