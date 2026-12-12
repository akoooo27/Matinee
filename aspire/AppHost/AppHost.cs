using Aspire.Hosting.Azure;
using Aspire.Hosting.Dotnet;
using Aspire.Hosting.EntityFrameworkCore;

IDistributedApplicationBuilder builder = DistributedApplication.CreateBuilder(args);

IResourceBuilder<ParameterResource> resendApiToken = builder.AddParameter("resend-api-token", secret: true);

IResourceBuilder<AzureKeyVaultResource> keyVault = builder.AddAzureKeyVault("key-vault");

IResourceBuilder<AzureKeyVaultSecretResource> resendApiTokenSecret =
    keyVault.AddSecret
    (
        name: "resend-api-token-secret",
        secretName: "resend-api-token",
        resendApiToken
    );

IResourceBuilder<SqlServerServerResource> sqlServer = builder.AddSqlServer("sql-server");

IResourceBuilder<SqlServerDatabaseResource> usersDb = sqlServer.AddDatabase("users-db", "UserDb");

IResourceBuilder<SqlServerDatabaseResource> identityServerDb =
    sqlServer.AddDatabase("identity-server-db", "IdentityServerDb");

IResourceBuilder<DotnetProjectResource> identityApi = builder
    .AddDotnetProject("identity-api", "../../src/identity/Identity.Api/Identity.Api.csproj")
    .WithReference(usersDb)
    .WithReference(identityServerDb)
    .WithEnvironment("Resend__ApiToken", resendApiTokenSecret.Resource)
    .WaitFor(usersDb)
    .WaitFor(identityServerDb)
    .WaitFor(keyVault);

IResourceBuilder<EFMigrationResource> usersDbMigrations = identityApi
    .AddEFMigrations("users-db-migrations", "Identity.Api.Database.ApplicationDbContext")
    .WithMigrationOutputDirectory("Database/Migrations/Users")
    .WithMigrationNamespace("Identity.Api.Database.Migrations.Users")
    .RunDatabaseUpdateOnStart()
    .WaitFor(usersDb)
    .WaitFor(keyVault);

IResourceBuilder<EFMigrationResource> identityServerDbMigrations = identityApi
    .AddEFMigrations
    (
        "identity-server-db-migrations",
        "Duende.IdentityServer.EntityFramework.DbContexts.PersistedGrantDbContext"
    )
    .WithMigrationOutputDirectory("Database/Migrations/IdentityServer")
    .WithMigrationNamespace("Identity.Api.Database.Migrations.IdentityServer")
    .RunDatabaseUpdateOnStart()
    .WaitFor(identityServerDb)
    .WaitFor(keyVault);

identityApi
    .WaitForCompletion(usersDbMigrations)
    .WaitForCompletion(identityServerDbMigrations);

await builder.Build().RunAsync();
