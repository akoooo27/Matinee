using Duende.IdentityServer.EntityFramework.DbContexts;

using Identity.Api.Database;
using Identity.Api.Email;
using Identity.Api.IdentityServer;
using Identity.Api.Users;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Options;

using Resend;

namespace Identity.Api;

internal static class DependencyInjection
{
    private const string IdentityServerDbConnectionName = "identity-server-db";

    public static IHostApplicationBuilder AddInfrastructure(this IHostApplicationBuilder builder)
    {
        builder.AddDatabase();

        builder.Services
            .AddIdentityProvider()
            .AddEmailSender(builder.Configuration);

        return builder;
    }

    public static IHostApplicationBuilder AddPresentation(this IHostApplicationBuilder builder)
    {
        builder.Services.AddProblemDetails();

        builder.Services.AddRazorPages();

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

        builder.AddSqlServerDbContext<PersistedGrantDbContext>
        (
            IdentityServerDbConnectionName,
            configureDbContextOptions: options =>
            {
                options.UseSqlServer(sqlServer =>
                {
                    sqlServer.MigrationsAssembly(typeof(DependencyInjection).Assembly);
                    sqlServer.MigrationsHistoryTable(HistoryRepository.DefaultTableName,
                        DatabaseSchemas.IdentityServer);
                });
            }
        );
    }

    private static IServiceCollection AddIdentityProvider(this IServiceCollection services)
    {
        services.AddAuthorization();

        services
            .AddIdentity<ApplicationUser, IdentityRole<Guid>>(options =>
            {
                options.Stores.SchemaVersion = IdentitySchemaVersions.Version3;
            })
            .AddDefaultTokenProviders()
            .AddEntityFrameworkStores<ApplicationDbContext>();

        services
            .AddIdentityServer()
            .AddAspNetIdentity<ApplicationUser>()
            .AddInMemoryIdentityResources(IdentityServerConfiguration.IdentityResources)
            .AddInMemoryClients(IdentityServerConfiguration.Clients)
            .AddEntityFrameworkOperationalStore(options =>
            {
                options.DefaultSchema = DatabaseSchemas.IdentityServer;
                options.EnablePooling = true;
                options.EnableTokenCleanup = true;
            })
            .AddServerSideSessions();

        return services;
    }

    private static void AddEmailSender(this IServiceCollection services, IConfiguration configuration)
    {
        services
            .AddOptions<ResendOptions>()
            .Bind(configuration.GetSection(ResendOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddResend(_ => { });

        services
            .AddOptions<ResendClientOptions>()
            .Configure<IOptions<ResendOptions>>((client, resendOptions) =>
            {
                client.ApiToken = resendOptions.Value.ApiToken;
            });

        services.AddTransient<IEmailSender<ApplicationUser>, ResendEmailSender>();
    }
}
