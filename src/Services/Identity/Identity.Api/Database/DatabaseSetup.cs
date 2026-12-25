using Duende.IdentityServer.EntityFramework.DbContexts;

using Microsoft.EntityFrameworkCore;

namespace Identity.Api.Database;

internal static class DatabaseSetup
{
    private const string ConnectionName = "identity-db";

    public static IHostApplicationBuilder AddDatabase(this IHostApplicationBuilder builder)
    {
        builder.AddNpgsqlDbContext<ApplicationDbContext>(
            ConnectionName,
            configureDbContextOptions: options =>
            {
                options.UseNpgsql(npgsql =>
                {
                    npgsql.MigrationsHistoryTable("__ef_migrations_history", Schemas.IdentityCore);
                });

                options.UseSnakeCaseNamingConvention();
            });

        builder.AddNpgsqlDbContext<PersistedGrantDbContext>(
            ConnectionName,
            configureDbContextOptions: options =>
            {
                options.UseNpgsql(npgsql =>
                {
                    npgsql
                        .MigrationsAssembly(typeof(ApplicationDbContext).Assembly)
                        .MigrationsHistoryTable("__ef_migrations_history", Schemas.IdentityServer);
                });

                options.UseSnakeCaseNamingConvention();
            });

        builder.AddNpgsqlDbContext<DataProtectionDbContext>(
            ConnectionName,
            configureDbContextOptions: static options =>
            {
                options.UseNpgsql(static npgsql =>
                {
                    npgsql.MigrationsHistoryTable("__ef_migrations_history", Schemas.DataProtection);
                });

                options.UseSnakeCaseNamingConvention();
            });

        return builder;
    }
}
