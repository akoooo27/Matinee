using Duende.IdentityServer.EntityFramework.DbContexts;

using Microsoft.EntityFrameworkCore;

namespace Identity.Api.Database;

internal static class DatabaseSetup
{
    public static IHostApplicationBuilder AddDatabase(this IHostApplicationBuilder builder)
    {
        builder.AddNpgsqlDbContext<ApplicationDbContext>(
            ApplicationDbContext.ConnectionName,
            configureDbContextOptions: options =>
            {
                options.UseNpgsql(npgsql =>
                {
                    npgsql.MigrationsHistoryTable("__ef_migrations_history", Schemas.IdentityCore);
                });

                options.UseSnakeCaseNamingConvention();
            });

        builder.AddNpgsqlDbContext<PersistedGrantDbContext>(
            ApplicationDbContext.ConnectionName,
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

        return builder;
    }
}
