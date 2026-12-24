IDistributedApplicationBuilder builder = DistributedApplication.CreateBuilder(args);

builder.AddPostgres("postgres")
    .WithPgWeb()
    .WithDataVolume();

builder.AddDotnetProject("identity-api", "../../src/Services/Identity/Identity.Api/Identity.Api.csproj")
    .WithHttpHealthCheck("/health");

await builder.Build().RunAsync();
