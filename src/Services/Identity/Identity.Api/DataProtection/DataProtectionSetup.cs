using Identity.Api.Database;

using Microsoft.AspNetCore.DataProtection;

namespace Identity.Api.DataProtection;

internal static class DataProtectionSetup
{
    public static IHostApplicationBuilder AddDataProtection(this IHostApplicationBuilder builder)
    {
        builder.Services
            .AddDataProtection()
            .SetApplicationName($"Matinee.Identity.Api.{builder.Environment.EnvironmentName}")
            .PersistKeysToDbContext<DataProtectionDbContext>();

        return builder;
    }
}
