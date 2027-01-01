using Notifications.Api;

using ServiceDefaults;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.AddInfrastructure();

WebApplication app = builder.Build();

app.MapDefaultEndpoints();

await app.RunAsync();
