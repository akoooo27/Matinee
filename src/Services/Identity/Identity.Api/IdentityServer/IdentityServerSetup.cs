using Identity.Api.Database;
using Identity.Api.IdentityCore.Entities;

namespace Identity.Api.IdentityServer;

internal static class IdentityServerSetup
{
    public static void AddIdentityServer(this IHostApplicationBuilder builder)
    {
        builder.Services
            .AddIdentityServer()
            .AddAspNetIdentity<ApplicationUser>()
            .AddInMemoryIdentityResources(IdentityServerConfiguration.GetIdentityResources())
            .AddEntityFrameworkOperationalStore(options =>
            {
                options.EnablePooling = true;

                options.DefaultSchema = Schemas.IdentityServer;

                options.PersistedGrants.Name = "persisted_grants";
                options.DeviceFlowCodes.Name = "device_codes";
                options.Keys.Name = "keys";
                options.ServerSideSessions.Name = "server_side_sessions";
                options.PushedAuthorizationRequests.Name = "pushed_authorization_requests";
                options.SamlSigninStates.Name = "saml_signin_states";
                options.SamlLogoutSessions.Name = "saml_logout_sessions";
                options.SamlLogoutSessionRequestIndices.Name = "saml_logout_session_request_indices";

                options.EnableTokenCleanup = true;
                options.TokenCleanupInterval = 3600;
            });
    }
}
