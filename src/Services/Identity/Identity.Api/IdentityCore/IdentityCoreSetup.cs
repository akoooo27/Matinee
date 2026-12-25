using Identity.Api.Database;
using Identity.Api.IdentityCore.Entities;

using Microsoft.AspNetCore.Identity;

namespace Identity.Api.IdentityCore;

internal static class IdentitySetup
{
    public static IHostApplicationBuilder AddIdentityProvider(this IHostApplicationBuilder builder)
    {
        builder.Services
            .AddIdentity<ApplicationUser, IdentityRole<Guid>>(ConfigureAccounts)
            .AddDefaultTokenProviders()
            .AddEntityFrameworkStores<ApplicationDbContext>();

        return builder;
    }

    private static void ConfigureAccounts(IdentityOptions options)
    {
        options.Stores.SchemaVersion = IdentitySchemaVersions.Version3;
    }
}
