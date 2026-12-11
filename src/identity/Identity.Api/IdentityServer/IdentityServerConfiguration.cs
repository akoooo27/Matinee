using Duende.IdentityServer.Models;

namespace Identity.Api.IdentityServer;

internal static class IdentityServerConfiguration
{
    public static IEnumerable<IdentityResource> IdentityResources =>
    [
        new IdentityResources.OpenId(),
        new IdentityResources.Profile(),
    ];

    public static IEnumerable<Client> Clients => [];
}
