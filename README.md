# Matinee

Matinee is my C# and .NET 11 implementation of the
[Movie Reservation System](https://roadmap.sh/projects/movie-reservation-system) from roadmap.sh.
I’m building an application for browsing showtimes, choosing seats and managing reservations.

**In development.** Aspire runs a standalone Blazor WebAssembly app and the Identity and
Notifications APIs. The frontend has one home page and makes no API calls yet. Identity serves
an OpenID Connect discovery document. Notifications is configured to send email to Mailpit, but
no application workflow sends email yet.

## Run locally

Install [.NET SDK 11.0.101](https://dotnet.microsoft.com/en-us/download/dotnet/11.0) and the
[Aspire CLI](https://aspire.dev/get-started/install-cli/). [`global.json`](global.json) requires that exact SDK.
With Docker running, restore the EF Core tool and start Aspire from the repository root.

```sh
dotnet tool restore
aspire run
```

Aspire starts PostgreSQL, RabbitMQ and Mailpit in Docker. Open the dashboard URL printed by Aspire
to find the ports it assigned.

- Open the **https** endpoint on `web`. At `/` you should see only “This is the Matinee website.”
  Refresh the page to check that Blazor starts again. The frontend can start before either API.
- Select **Manage** on `rabbitmq` to open the RabbitMQ management UI. For the login, reveal
  `RABBITMQ_DEFAULT_USER` and `RABBITMQ_DEFAULT_PASS` in the resource's environment variables.
- Open the `http` endpoint on `mailpit` to inspect captured email. The inbox starts empty.
  Starting the APIs and calling their health endpoints won't send a message.

Once both APIs are healthy, try these requests in another terminal. They use the default HTTPS
ports for [Identity](src/Services/Identity/Identity.Api/Properties/launchSettings.json) and
[Notifications](src/Services/Notifications/Notifications.Api/Properties/launchSettings.json).
If you started Aspire in isolated mode, use the URLs from the dashboard instead.

```sh
curl -fsS https://localhost:7166/health
curl -fsS https://localhost:7167/health
curl -fsS https://localhost:7166/.well-known/openid-configuration
```

Expect `Healthy` from both health checks and JSON with the issuer and protocol endpoints from
Identity's discovery document. The root path (`/`) returns 404 on both APIs.

[ServiceDefaults](aspire/ServiceDefaults/Extensions.cs) adds OpenTelemetry tracing for HTTP, EF Core
and Npgsql. It maps `/health` and `/alive` in development and excludes those probes from request traces.

If your machine doesn’t trust the local HTTPS certificate, run `dotnet dev-certs https --trust`.
Press `Ctrl+C` to stop Aspire. PostgreSQL and RabbitMQ keep their data in separate Docker volumes.

## Inside the web app

The [AppHost](aspire/AppHost/AppHost.cs) runs [Matinee.Web](src/Web/Matinee.Web/) through the
.NET 11 Blazor Gateway. For frontend work alone, run the following from the repository root
with Aspire stopped. Open the HTTPS URL printed in the terminal.

```sh
dotnet run --project src/Web/Matinee.Web --launch-profile https
```

The Gateway serves the app and reports its own health on `/health` in development. A green
check means the host is ready. To check the UI, open the page in a browser. The
[router](src/Web/Matinee.Web/App.razor) renders [Home](src/Web/Matinee.Web/Features/Home.razor)
using MudBlazor in the browser. Check the browser console for client errors and Aspire for
Gateway logs and HTTP traces. See the [frontend architecture decision](docs/frontend-architecture.md)
for the hosting trade-offs, dependency boundaries and guidance on adding features.

## Inside the Identity API

Duende IdentityServer uses ASP.NET Core Identity for user accounts. So far I’ve configured the
[`openid` identity resource](src/Services/Identity/Identity.Api/IdentityServer/IdentityServerConfiguration.cs).
There’s no registered client or sign-in page yet.

The three [EF Core contexts](src/Services/Identity/Identity.Api/Database/DatabaseSetup.cs) share one
PostgreSQL database, `identity-db`. Each has its own schema and migration history so I can change
the tables for one context independently of the others. The [Aspire AppHost](aspire/AppHost/AppHost.cs)
waits for all three migration jobs to finish and for RabbitMQ to be healthy before starting the API.

| Schema | What it stores |
| --- | --- |
| `identity_core` | [ASP.NET Core Identity](src/Services/Identity/Identity.Api/IdentityCore/IdentityCoreTables.cs) users, roles and claims |
| `identity_server` | [Duende IdentityServer](src/Services/Identity/Identity.Api/IdentityServer/IdentityServerSetup.cs) operational data, including persisted grants and device codes |
| `data_protection` | [ASP.NET Core Data Protection](src/Services/Identity/Identity.Api/DataProtection/DataProtectionSetup.cs) keys so the API can read protected data after a restart |

## Inside the Notifications API

`notifications-api` waits for its own PostgreSQL database, `notifications-db`, and the shared
RabbitMQ broker. In development it also waits for Mailpit. It can start independently of Identity
and its migrations.

The [EF Core context](src/Services/Notifications/Notifications.Api/Database/ApplicationDbContext.cs)
uses `notifications` as its default schema. There are no application migrations yet.

### Local email

The [AppHost](aspire/AppHost/AppHost.cs) starts Mailpit only for local development runs. It passes
the SMTP host and port to Notifications through `SmtpClientOptions__Server` and
`SmtpClientOptions__Port`. The [email setup](src/Services/Notifications/Notifications.Api/Email/EmailSetup.cs)
uses the built-in configuration binding in `jcamp.FluentEmail.MailKit`. No SMTP credentials or
fixed host ports are needed.

The [default sender](src/Services/Notifications/Notifications.Api/appsettings.json) is
`Matinee <no-reply@matinee.test>`. If the address is missing, the
[configuration helper](aspire/ServiceDefaults/ConfigurationExtensions.cs) reports the full key
(`Email:FromAddress`) at startup. The display name (`Email:FromName`) is optional.

The [project](src/Services/Notifications/Notifications.Api/Notifications.Api.csproj) embeds
`EmailTemplates/**/*.liquid` at build time. FluentEmail uses Fluid to render Liquid templates and
shared layouts with HTML encoding enabled. Unknown variables and filters cause rendering to fail.
There are no templates, consumers or email endpoints yet.

## Messaging

[Identity](src/Services/Identity/Identity.Api/Messaging/MessagingSetup.cs) and
[Notifications](src/Services/Notifications/Notifications.Api/Messaging/MessagingSetup.cs) each use
Wolverine for a durable inbox and transactional outbox. Wolverine creates and updates its tables
in the `wolverine` schema of each API's own database at startup. In production, provision each
schema with the corresponding API role as owner so it can upgrade its tables without permission
to create schemas or alter application tables.

RabbitMQ will carry integration events between services. Aspire supplies the broker URI through
`ConnectionStrings__rabbitmq`. Outside Aspire, supply an AMQP or AMQPS URI through the same environment
variable or set `ConnectionStrings:rabbitmq` in a .NET configuration provider such as user secrets.

Both APIs use sender-only connections and skip the per-instance request/reply queue.
With publisher confirms and tracking enabled, Wolverine waits for RabbitMQ to acknowledge
a publish before treating the outbox send as successful.
An acknowledgement does not guarantee that a queue matched or that a consumer processed the event.

Event contracts, exchanges, queues, bindings, routing keys, routing conventions and consumers are still
undecided. `PublishAsync` can succeed without writing an envelope if no route matches. Verify the
durable route and its broker bindings before relying on publication.

### Identity transactions

For operations that use `UserManager`, start a transaction inside EF's execution strategy **before**
the first Identity call, since the store saves internally. Resolve `UserManager` and
`IDbContextOutbox<ApplicationDbContext>` in the same fresh scope for each attempt. On success, stage
the event through the outbox, save the context and commit. Call `FlushOutgoingMessagesAsync()` after
the commit, outside the retry loop. In [Wolverine 7.4.4](Directory.Packages.props),
`SaveChangesAndFlushMessagesAsync()` would commit the active transaction itself.

## Build and test

You can build the [solution](sculpin.slnx) and run the tests from the repository root with just the pinned SDK.

```sh
dotnet restore sculpin.slnx --locked-mode
dotnet build sculpin.slnx --configuration Release --no-restore
dotnet test --solution sculpin.slnx --configuration Release --no-build
```

The seven xUnit tests cover [SharedKernel](src/Shared/SharedKernel/) domain events.
For example, [`HasDomainEventsBase`](src/Shared/SharedKernel/HasDomainEventsBase.cs) lets an entity
register events. The [collection tests](tests/SharedKernel.UnitTests/HasDomainEventsBaseTests.cs)
verify that callers can read pending events but cannot add to the collection directly.
Neither API has automated tests yet.

[CI](.github/workflows/ci.yml) runs on pull requests to `main` and pushes to `main`. It lints workflows,
builds with [warnings as errors](Directory.Build.props), checks for lock file changes and publishes
test results and coverage. The [C# coding guide](docs/coding-style.md) covers conventions for code review.

## Planned work

- Send account confirmation and password reset emails through Notifications.
- Add customer sign-in, movie listings, showtimes and seat availability.
- Support reservations and cancellations. If two customers request seat A7 for the same screening
  at the same time, only one reservation should succeed.
- Let administrators manage showtimes and review occupancy and revenue.

## Maintenance and credits

I maintain Matinee as a personal project and accept pull requests only from my own branches and Dependabot.
Please [report vulnerabilities privately](SECURITY.md).

My original work is licensed under [MIT](LICENSE). Parts of SharedKernel are adapted from
Steve Smith’s [Ardalis.SharedKernel](https://github.com/ardalis/Ardalis.SharedKernel) and retain
[his MIT notice](licenses/SharedKernel-MIT.txt). See [third-party notices](THIRD-PARTY-NOTICES.md)
for the full list of adapted and bundled files.
