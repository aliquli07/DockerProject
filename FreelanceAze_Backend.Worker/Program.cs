using FreelanceAze_Backend.Infrastructure;
using FreelanceAze_Backend.Infrastructure.Configuration;

EnvironmentBootstrapper.LoadDotEnv();

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddPdfWorkerInfrastructure(builder.Configuration);

var host = builder.Build();
await host.RunAsync();
