using Duende.IdentityServer.Models;

namespace Identity.Api.IdentityServer;

internal static class IdentityServerConfiguration
{
    public static IEnumerable<IdentityResource> GetIdentityResources() =>
    [
        new IdentityResources.OpenId()
    ];
}
