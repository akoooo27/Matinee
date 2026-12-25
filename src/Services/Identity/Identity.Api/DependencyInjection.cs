using Identity.Api.Database;
using Identity.Api.DataProtection;
using Identity.Api.IdentityCore;
using Identity.Api.IdentityServer;

namespace Identity.Api;

internal static class DependencyInjection
{
    public static IHostApplicationBuilder AddInfrastructure(this IHostApplicationBuilder builder)
    {
        builder
            .AddDatabase()
            .AddDataProtection()
            .AddIdentityProvider()
            .AddIdentityServer();

        builder.Services.AddAuthorization();

        return builder;
    }
}
