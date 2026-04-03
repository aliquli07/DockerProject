using FreelanceAze_Backend.Application.Common;
using FreelanceAze_Backend.Infrastructure;
using FreelanceAze_Backend.Persistence;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddPersistenceServices(builder.Configuration);
builder.Services.AddApplicationServices();
builder.Services.AddPdfWorkerInfrastructure(builder.Configuration);

var host = builder.Build();
await host.RunAsync();
