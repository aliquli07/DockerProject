using FreelanceAze_Backend.Infrastructure;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddPdfWorkerInfrastructure(builder.Configuration);

var host = builder.Build();
await host.RunAsync();
