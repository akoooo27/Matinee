# Matinee

Matinee is my C# and .NET 11 implementation of the
[Movie Reservation System](https://roadmap.sh/projects/movie-reservation-system) from roadmap.sh.
I’m building a backend for browsing showtimes, choosing seats and managing reservations.

**In development.** The Identity API runs locally with PostgreSQL and RabbitMQ and serves an OpenID Connect
discovery document. Customer sign-in, showtimes and reservations are still planned.

## Run locally

Install [.NET SDK 11.0.101](https://dotnet.microsoft.com/en-us/download/dotnet/11.0) and the
[Aspire CLI](https://aspire.dev/get-started/install-cli/). [`global.json`](global.json) requires that exact SDK.
With Docker running, restore the EF Core tool and start Aspire from the repository root.

```sh
dotnet tool restore
aspire run
```

Aspire starts PostgreSQL and RabbitMQ in Docker. Open the dashboard URL printed by Aspire and
select **Manage** on `rabbitmq` to open the RabbitMQ management UI. Aspire assigns the host port.
For the login, reveal `RABBITMQ_DEFAULT_USER` and `RABBITMQ_DEFAULT_PASS` in the resource's
environment variables in the dashboard.

Once `identity-api` is healthy, try these requests in another terminal.
They use the [default HTTPS port](src/Services/Identity/Identity.Api/Properties/launchSettings.json).

```sh
curl -fsS https://localhost:7166/health
curl -fsS https://localhost:7166/.well-known/openid-configuration
```

Expect `Healthy` from the first request and JSON with the issuer and protocol endpoints from the second.
The root path (`/`) returns 404.

If your machine doesn’t trust the local HTTPS certificate, run `dotnet dev-certs https --trust`.
Press `Ctrl+C` to stop Aspire. PostgreSQL and RabbitMQ keep their data in separate Docker volumes.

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

### Messaging

[Wolverine](src/Services/Identity/Identity.Api/Messaging/MessagingSetup.cs) stores its durable inbox and
transactional outbox in PostgreSQL. It owns the `wolverine` schema in `identity-db` and creates and
updates its tables at API startup, after the three EF migrations.
In production, provision the schema with the API role as owner so it can upgrade its tables without
permission to create schemas or alter Identity tables.

RabbitMQ will carry integration events between services. Aspire supplies the broker URI through
`ConnectionStrings__rabbitmq`. Outside Aspire, supply an AMQP or AMQPS URI through the same environment
variable or set `ConnectionStrings:rabbitmq` in a .NET configuration provider such as user secrets.

Wolverine manages the connection. The API only needs a sending connection, so it skips the listening
connection and the per-instance request/reply queue. Publisher confirms and confirmation tracking make
Wolverine wait for RabbitMQ to acknowledge a publish before treating the outbox send as successful.
An acknowledgement does not guarantee that a queue matched or that a consumer processed the event.

Event contracts, exchanges, queues, bindings, routing keys, routing conventions and consumers are still
undecided. `PublishAsync` can succeed without writing an envelope if no route matches. Verify the
durable route and its broker bindings before relying on publication.

For operations that use `UserManager`, start a transaction inside EF's execution strategy **before**
the first Identity call, since the store saves internally. Resolve `UserManager` and
`IDbContextOutbox<ApplicationDbContext>` in the same fresh scope for each attempt. On success, stage
the event through the outbox, save the context and commit. Call `FlushOutgoingMessagesAsync()` after
the commit, outside the retry loop. In Wolverine 7.4.3, `SaveChangesAndFlushMessagesAsync()` would
commit the active transaction itself.

[ServiceDefaults](aspire/ServiceDefaults/Extensions.cs) adds OpenTelemetry tracing for HTTP, EF Core
and Npgsql. It maps `/health` and `/alive` in development and excludes those probes from request traces.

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
The Identity API has no automated tests yet.

[CI](.github/workflows/ci.yml) runs on pull requests to `main` and pushes to `main`. It lints workflows,
builds with [warnings as errors](Directory.Build.props), checks for lock file changes and publishes
test results and coverage. The [C# coding guide](docs/coding-style.md) covers conventions for code review.

## Planned work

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
