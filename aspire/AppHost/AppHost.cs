using Aspire.Hosting.Dotnet;
using Aspire.Hosting.EntityFrameworkCore;

IDistributedApplicationBuilder builder = DistributedApplication.CreateBuilder(args);

IResourceBuilder<PostgresDatabaseResource> identityDb = builder
    .AddPostgres("postgres")
    .WithPgWeb()
    .WithDataVolume()
    .AddDatabase("identity-db");

IResourceBuilder<DotnetProjectResource> identityApi = builder
    .AddDotnetProject("identity-api", "../../src/Services/Identity/Identity.Api/Identity.Api.csproj")
    .WithReference(identityDb)
    .WithHttpHealthCheck("/health");

IResourceBuilder<EFMigrationResource> identityCoreMigrations = identityApi
    .AddEFMigrations("identity-core-migrations", "Identity.Api.Database.ApplicationDbContext")
    .WithMigrationOutputDirectory("Database/Migrations/IdentityCore")
    .WaitFor(identityDb)
    .RunDatabaseUpdateOnStart();

IResourceBuilder<EFMigrationResource> identityServerMigrations = identityApi
    .AddEFMigrations(
        "identity-server-migrations",
        "Duende.IdentityServer.EntityFramework.DbContexts.PersistedGrantDbContext")
    .WithMigrationOutputDirectory("Database/Migrations/IdentityServer")
    .WaitFor(identityDb)
    .RunDatabaseUpdateOnStart();

IResourceBuilder<EFMigrationResource> dataProtectionMigrations = identityApi
    .AddEFMigrations("identity-data-protection-migrations", "Identity.Api.Database.DataProtectionDbContext")
    .WithMigrationOutputDirectory("Database/Migrations/DataProtection")
    .WaitFor(identityDb)
    .RunDatabaseUpdateOnStart();

identityApi
    .WaitForCompletion(identityCoreMigrations)
    .WaitForCompletion(identityServerMigrations)
    .WaitForCompletion(dataProtectionMigrations);

await builder.Build().RunAsync();
