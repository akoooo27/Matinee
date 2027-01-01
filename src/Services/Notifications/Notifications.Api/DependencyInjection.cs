using Notifications.Api.Database;
using Notifications.Api.Email;
using Notifications.Api.Messaging;

namespace Notifications.Api;

internal static class DependencyInjection
{
    public static IHostApplicationBuilder AddInfrastructure(this IHostApplicationBuilder builder)
    {
        return builder
            .AddDatabase()
            .AddMessaging()
            .AddEmail();
    }
}
