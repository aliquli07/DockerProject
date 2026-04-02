using FreelanceAze_Backend.Api.Extensions;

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
