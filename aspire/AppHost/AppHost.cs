using Aspire.Hosting.Dotnet;
using Aspire.Hosting.EntityFrameworkCore;

using Microsoft.Extensions.Hosting;

IDistributedApplicationBuilder builder = DistributedApplication.CreateBuilder(args);

IResourceBuilder<PostgresServerResource> postgres = builder
    .AddPostgres("postgres")
    .WithPgWeb()
    .WithDataVolume();

IResourceBuilder<PostgresDatabaseResource> identityDb = postgres.AddDatabase("identity-db");
IResourceBuilder<PostgresDatabaseResource> notificationsDb = postgres.AddDatabase("notifications-db");

IResourceBuilder<RabbitMQServerResource> rabbitMq = builder
    .AddRabbitMQ("rabbitmq")
    .WithManagementPlugin()
    .WithDataVolume();

IResourceBuilder<DotnetProjectResource> identityApi = builder
    .AddDotnetProject("identity-api", "../../src/Services/Identity/Identity.Api/Identity.Api.csproj")
    .WithReference(identityDb)
    .WithReference(rabbitMq)
    .WaitFor(rabbitMq)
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

IResourceBuilder<DotnetProjectResource> notificationsApi = builder
    .AddDotnetProject(
        "notifications-api",
        "../../src/Services/Notifications/Notifications.Api/Notifications.Api.csproj")
    .WithReference(notificationsDb)
    .WithReference(rabbitMq)
    .WaitFor(notificationsDb)
    .WaitFor(rabbitMq)
    .WithHttpHealthCheck("/health");

if (builder.ExecutionContext.IsRunMode && builder.Environment.IsDevelopment())
{
    IResourceBuilder<MailPitContainerResource> mailPit = builder.AddMailPit("mailpit");

    notificationsApi
        .WithEnvironment("SmtpClientOptions__Server", mailPit.Resource.Host)
        .WithEnvironment("SmtpClientOptions__Port", mailPit.Resource.Port)
        .WaitFor(mailPit);
}

builder
    .AddDotnetProject("web", "../../src/Web/Matinee.Web/Matinee.Web.csproj")
    .WithHttpHealthCheck("/health");

await builder.Build().RunAsync();
