using FreelanceAze_Backend.Infrastructure;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddEmailWorkerInfrastructure(builder.Configuration);

var host = builder.Build();
await host.RunAsync();
