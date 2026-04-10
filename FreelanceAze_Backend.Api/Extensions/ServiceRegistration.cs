using System.Text.Json.Serialization;
using FluentValidation;
using FluentValidation.AspNetCore;
using FreelanceAze_Backend.Api.Filters;
using FreelanceAze_Backend.Api.Middlewares;
using FreelanceAze_Backend.Application.Common;
using FreelanceAze_Backend.Application.Validators;
using FreelanceAze_Backend.Infrastructure;
using FreelanceAze_Backend.Infrastructure.Seed;
using FreelanceAze_Backend.Infrastructure.Services.Workspace;
using FreelanceAze_Backend.Infrastructure.Settings;
using FreelanceAze_Backend.Persistence;
using FreelanceAze_Backend.Persistence.Bootstrap;
using FreelanceAze_Backend.Persistence.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace FreelanceAze_Backend.Api.Extensions;

public static class ServiceRegistration
{
    public const string FrontendCorsPolicyName = "AllowFrontend";

    public static IServiceCollection AddApiServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddFrontendCors(configuration);
        services.AddPersistenceServices(configuration);
        services.AddOptions<AppUrlSettings>()
            .Bind(configuration.GetSection("AppUrlSettings"))
            .ValidateDataAnnotations()
            .Validate(settings => Uri.TryCreate(settings.FrontendBaseUrl, UriKind.Absolute, out _), "AppUrlSettings:FrontendBaseUrl must be an absolute URL.")
            .ValidateOnStart();
        services.AddOptions<JwtSettings>()
            .Bind(configuration.GetSection("JwtSettings"))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddHttpContextAccessor();
        services.AddApplicationServices();
        services.AddInfrastructureServices(configuration);
        services.AddHealthChecks();
        services.AddSignalR();

        services.AddScoped<AuditTrailActionFilter>();
        services.AddScoped<InternalServiceTokenFilter>();
        services.AddControllers(options =>
            {
                options.Filters.AddService<AuditTrailActionFilter>();
            })
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
            });

        services.AddFluentValidationAutoValidation();
        services.AddValidatorsFromAssemblyContaining<ValidationAssemblyMarker>();
        services.Configure<ApiBehaviorOptions>(options =>
        {
            options.InvalidModelStateResponseFactory = context =>
            {
                var errors = context.ModelState
                    .Where(entry => entry.Value?.Errors.Count > 0)
                    .ToDictionary(
                        entry => entry.Key,
                        entry => entry.Value!.Errors
                            .Select(error => string.IsNullOrWhiteSpace(error.ErrorMessage) ? "Validation error." : error.ErrorMessage)
                            .ToArray());

                var response = FreelanceAze_Backend.Application.Common.Responses.ApiResponse<string>.Fail("Validation failed.", errors);
                return new BadRequestObjectResult(response);
            };
        });

        return services;
    }

    public static async Task InitializeApplicationAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        await dbContext.Database.MigrateAsync();
        await MarketplacePortalSchemaBootstrapper.EnsureCreatedAsync(dbContext);
        await RoleSeeder.SeedAsync(app.Services);
    }

    public static WebApplication UseApiPipeline(this WebApplication app)
    {
        app.UseForwardedHeaders(new ForwardedHeadersOptions
        {
            ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
        });
        app.UseHttpsRedirection();
        app.UseCors(FrontendCorsPolicyName);
        app.UseWebSockets();
        app.UseMiddleware<GlobalExceptionMiddleware>();
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseMiddleware<AuditTrailFallbackMiddleware>();

        app.Map("/ws/chat", async context =>
        {
            var realtimeNotifier = context.RequestServices.GetRequiredService<WorkspaceRealtimeNotifier>();
            await realtimeNotifier.HandleConnectionAsync(context);
        });

        app.MapHealthChecks("/health");
        app.MapHub<WorkspaceNotificationHub>("/hubs/workspace-notifications");
        app.MapControllers();

        return app;
    }

    private static IServiceCollection AddFrontendCors(this IServiceCollection services, IConfiguration configuration)
    {
        var frontendBaseUrl = configuration["AppUrlSettings:FrontendBaseUrl"];

        services.AddCors(options =>
        {
            options.AddPolicy(FrontendCorsPolicyName, policy =>
            {
                policy.SetIsOriginAllowed(origin =>
                    {
                        if (!Uri.TryCreate(origin, UriKind.Absolute, out var uri))
                        {
                            return false;
                        }

                        var isLocalHost = uri.Host.Equals("localhost", StringComparison.OrdinalIgnoreCase) ||
                                          uri.Host.Equals("127.0.0.1", StringComparison.OrdinalIgnoreCase);
                        var isHttpScheme = uri.Scheme.Equals(Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase) ||
                                           uri.Scheme.Equals(Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase);

                        if (isLocalHost && isHttpScheme)
                        {
                            return true;
                        }

                        return !string.IsNullOrWhiteSpace(frontendBaseUrl) &&
                               Uri.TryCreate(frontendBaseUrl, UriKind.Absolute, out var configuredFrontendUri) &&
                               string.Equals(uri.GetLeftPart(UriPartial.Authority), configuredFrontendUri.GetLeftPart(UriPartial.Authority), StringComparison.OrdinalIgnoreCase);
                    })
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials();
            });
        });

        return services;
    }
}
