using Microsoft.EntityFrameworkCore;

namespace Notifications.Api.Database;

internal static class DatabaseSetup
{
    public const string ConnectionName = "notifications-db";

    public static IHostApplicationBuilder AddDatabase(this IHostApplicationBuilder builder)
    {
        builder.AddNpgsqlDbContext<ApplicationDbContext>(
            ConnectionName,
            configureDbContextOptions: static options =>
            {
                options.UseNpgsql(static npgsql =>
                    npgsql.MigrationsHistoryTable("__ef_migrations_history", Schemas.Notifications));

                options.UseSnakeCaseNamingConvention();
            });

        return builder;
    }
}
