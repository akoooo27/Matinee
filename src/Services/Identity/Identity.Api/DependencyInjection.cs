using Identity.Api.Database;
using Identity.Api.DataProtection;
using Identity.Api.IdentityCore;
using Identity.Api.IdentityServer;
using Identity.Api.Messaging;

namespace Identity.Api;

internal static class DependencyInjection
{
    public static IHostApplicationBuilder AddInfrastructure(this IHostApplicationBuilder builder)
    {
        builder
            .AddDatabase()
            .AddMessaging()
            .AddDataProtection()
            .AddIdentityProvider()
            .AddIdentityServer();

        builder.Services.AddAuthorization();

        return builder;
    }
}
