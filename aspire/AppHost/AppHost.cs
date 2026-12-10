IDistributedApplicationBuilder builder = DistributedApplication.CreateBuilder(args);

IResourceBuilder<SqlServerServerResource> sqlServer = builder.AddSqlServer("sql-server");

IResourceBuilder<SqlServerDatabaseResource> usersDb = sqlServer.AddDatabase("users-db", "UserDb");

IResourceBuilder<SqlServerDatabaseResource> identityServerDb =
    sqlServer.AddDatabase("identity-server-db", "IdentityServerDb");

builder.AddDotnetProject("identity-api", "../../src/identity/Identity.Api/Identity.Api.csproj")
    .WithReference(usersDb)
    .WithReference(identityServerDb)
    .WaitFor(usersDb)
    .WaitFor(identityServerDb);

await builder.Build().RunAsync();
