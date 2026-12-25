using Identity.Api;

using ServiceDefaults;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.AddInfrastructure();

WebApplication app = builder.Build();

app.UseRouting();
app.UseIdentityServer();
app.UseAuthorization();

app.MapDefaultEndpoints();

await app.RunAsync();
