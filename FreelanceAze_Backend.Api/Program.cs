using FreelanceAze_Backend.Api.Extensions;
using FreelanceAze_Backend.Infrastructure.Configuration;

EnvironmentBootstrapper.LoadDotEnv();

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddApiServices(builder.Configuration)
    .AddAppIdentity()
    .AddJwtAuthentication(builder.Configuration)
    .AddAppSwagger();

var app = builder.Build();

await app.InitializeApplicationAsync();

app.UseAppSwagger();
app.UseApiPipeline();

app.Run();
