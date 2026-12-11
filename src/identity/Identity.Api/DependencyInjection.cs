using Identity.Api.Database;
using Identity.Api.Users;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Identity.Api;

internal static class DependencyInjection
{
    public static IHostApplicationBuilder AddInfrastructure(this IHostApplicationBuilder builder)
    {
        builder.AddDatabase();

        builder.Services.AddIdentityProvider();

        return builder;
    }

    public static IHostApplicationBuilder AddPresentation(this IHostApplicationBuilder builder)
    {
        builder.Services.AddProblemDetails();

        return builder;
    }

    private static void AddDatabase(this IHostApplicationBuilder builder)
    {
        builder.AddSqlServerDbContext<ApplicationDbContext>
        (
            ApplicationDbContext.ConnectionName,
            configureDbContextOptions: options =>
            {
                options.UseSqlServer(sqlServer =>
                {
                    sqlServer.MigrationsHistoryTable(HistoryRepository.DefaultTableName, DatabaseSchemas.Users);
                });
            }
        );
    }

    private static void AddIdentityProvider(this IServiceCollection services)
    {
        services.AddAuthorization();

        services
            .AddIdentity<ApplicationUser, IdentityRole<Guid>>(options =>
            {
                options.Stores.SchemaVersion = IdentitySchemaVersions.Version3;
            })
            .AddDefaultTokenProviders()
            .AddEntityFrameworkStores<ApplicationDbContext>();
    }
}
