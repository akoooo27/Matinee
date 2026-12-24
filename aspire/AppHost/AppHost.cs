IDistributedApplicationBuilder builder = DistributedApplication.CreateBuilder(args);

builder.AddPostgres("postgres")
    .WithPgWeb()
    .WithDataVolume();

await builder.Build().RunAsync();
