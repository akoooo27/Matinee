# Matinee

My take on the [Movie Reservation System](https://roadmap.sh/projects/movie-reservation-system) project from roadmap.sh.

## Status

Early groundwork:

- **SharedKernel** has domain building blocks, with unit tests.
- **Identity.Api** is the identity service. It stores users with ASP.NET Core Identity through EF Core in
  `UserDb` and runs Duende IdentityServer on top of it. Identity resources and clients are defined in code;
  IdentityServer's operational data (signing keys, persisted grants, server-side sessions) is stored through
  EF Core in `IdentityServerDb`. There are no clients and no login UI yet. The Aspire AppHost applies the
  migrations of both databases before starting it.
- GitHub Actions builds and tests every pull request; see [Continuous integration](#continuous-integration).

## Tech stack

- .NET 11 (`net11.0`)
- [Aspire](https://aspire.dev) 17 for local orchestration, with a shared ServiceDefaults project
  (OpenTelemetry, health checks, service discovery, HTTP resilience) and the EF Core migrations integration
  (`Aspire.Hosting.EntityFrameworkCore`, which ships only as previews)
- SQL Server, run as a container by the AppHost
- EF Core 11 and ASP.NET Core Identity (schema version 3, which includes passkeys)
- Duende IdentityServer 8.1 with the ASP.NET Core Identity integration, in-memory configuration, the EF Core
  operational store and server-side sessions
- MediatR.Contracts for the domain event contract
- xUnit v3 on Microsoft.Testing.Platform, with Shouldly for assertions

## Repository layout

```text
.config/
  dotnet-tools.json         Local tools (dotnet-ef)
.github/
  workflows/                CI, commit message check and workflow lint
  dependabot.yml            Weekly dependency updates
aspire/
  AppHost/                  Aspire AppHost: SQL Server, the identity API and its database migrations
  ServiceDefaults/          Shared service wiring: OpenTelemetry, health checks, service discovery, resilience
src/
  identity/Identity.Api/    Identity service (ASP.NET Core Identity + Duende IdentityServer, in progress)
  shared/SharedKernel/      Domain building blocks shared by the services
tests/
  shared/SharedKernel.Tests/
Directory.Build.props       Target framework and analyzer settings for every project
Directory.Packages.props    Central package versions
Matinee.slnx                Solution
aspire.config.json          Points the Aspire CLI at the AppHost
global.json                 Pins the .NET SDK and selects Microsoft.Testing.Platform as the test runner
```

## Local orchestration

The AppHost declares these resources:

| Resource | What it is |
|---|---|
| `sql-server` | SQL Server container |
| `users-db` | Database `UserDb` on `sql-server`, for ASP.NET Core Identity |
| `identity-server-db` | Database `IdentityServerDb` on `sql-server`, for IdentityServer's operational store only; its configuration is defined in code |
| `users-db-migrations` | EF Core migrations for Identity.Api's `ApplicationDbContext`. It waits for `users-db` and applies pending migrations when the AppHost starts |
| `identity-server-db-migrations` | EF Core migrations for Duende's `PersistedGrantDbContext`. It waits for `identity-server-db` and applies pending migrations when the AppHost starts |
| `identity-api` | `src/identity/Identity.Api`. It references both databases, waits for both, and starts only after both migration resources have finished |

Start order: `sql-server` and its two databases first, then `users-db-migrations` and
`identity-server-db-migrations` side by side, and `identity-api` last, once both migration resources have
finished.

`identity-api` receives the connection strings as `ConnectionStrings__users-db` and
`ConnectionStrings__identity-server-db`. Code in Identity.Api must request them by these resource names, not
by the database names.

## Identity database

ASP.NET Core Identity keeps its tables in `UserDb`, in the `Users` schema, without the `AspNet` prefix:
`Users`, `Roles`, `UserRoles`, `UserClaims`, `UserLogins`, `UserTokens`, `RoleClaims` and `UserPasskeys`. The
EF Core migrations history table, `__EFMigrationsHistory`, is in the same schema.

## IdentityServer database

`IdentityServerDb` holds IdentityServer's operational data only: Identity.Api registers Duende's Entity
Framework operational store (`PersistedGrantDbContext`) and no configuration store. Identity resources and
clients are defined in code, in `src/identity/Identity.Api/IdentityServer/IdentityServerConfiguration.cs`; so
far that is the `openid` and `profile` identity resources and no clients.

The tables are in the `IdentityServer` schema and keep Duende's names: `PersistedGrants`, `DeviceCodes`,
`Keys`, `ServerSideSessions`, `PushedAuthorizationRequests`, `SamlSigninStates`, `SamlLogoutSessions` and
`SamlLogoutSessionRequestIndices`. The EF Core migrations history table, `__EFMigrationsHistory`, is in the
same schema. Signing keys and server-side sessions are stored here. The token cleanup removes expired grants,
device codes, pushed authorization requests and SAML state every hour; IdentityServer removes expired
server-side sessions itself.

## Migrations

Only the migration resources apply migrations; Identity.Api never migrates a database itself. Each context
keeps its migrations in its own folder under `src/identity/Identity.Api/Database/Migrations`:

| Context | Database | Folder | Migration resource |
|---|---|---|---|
| `ApplicationDbContext` | `UserDb` | `Database/Migrations/Users` | `users-db-migrations` |
| `PersistedGrantDbContext` | `IdentityServerDb` | `Database/Migrations/IdentityServer` | `identity-server-db-migrations` |

To add a migration, either run the **Add Migration...** command on the context's migration resource in the
Aspire dashboard, or run:

```bash
dotnet ef migrations add <Name> --project src/identity/Identity.Api --context ApplicationDbContext --output-dir Database/Migrations/Users
dotnet ef migrations add <Name> --project src/identity/Identity.Api --context PersistedGrantDbContext --output-dir Database/Migrations/IdentityServer
```

Identity.Api has two contexts, so every `dotnet ef` command needs `--context`. The EF Core tools need no
connection string to add, remove, list or script migrations. To update a database without Aspire, pass one
with `dotnet ef database update --context <Context> --connection "<connection string>"`. Files under
`Database/Migrations`, subfolders included, are treated as generated code, so the analyzers skip them. When
Duende IdentityServer is upgraded, check its upgrade guide for schema changes and add a
`PersistedGrantDbContext` migration for them.

## SharedKernel

Base types adapted from [Ardalis.SharedKernel](https://github.com/ardalis/Ardalis.SharedKernel):

- `EntityBase`, `EntityBase<TId>` and `EntityBase<T, TId>`: entities that collect domain events
- `HasDomainEventsBase` / `IHasDomainEvents`: register, expose and clear domain events
- `DomainEventBase` / `IDomainEvent`: domain events stamped with a `DateTimeOffset OccurredAt`
- `IAggregateRoot`: marker interface for aggregate roots
- `IDomainEventDispatcher`: dispatch contract; no implementation yet

Where it differs from upstream:

- Domain events implement `MediatR.INotification` from MediatR.Contracts, not the upstream mediator library.
- `OccurredAt` is passed to the `DomainEventBase` constructor instead of being read from the clock, so an
  aggregate stamps its events with the time its operation was given.
- There is no `IDomainEventHandler` until a dispatcher exists.

## Getting started

Prerequisites:

- .NET SDK 11.0.101, the exact version `global.json` pins (`rollForward` is `disable`)
- A container runtime such as Docker Desktop or Podman, for the SQL Server container
- [Aspire CLI](https://aspire.dev) (optional, for `aspire run`)

```bash
dotnet tool restore              # dotnet-ef
dotnet build Matinee.slnx
dotnet test --solution Matinee.slnx
aspire run                       # finds the AppHost through aspire.config.json
```

`global.json` opts `dotnet test` into Microsoft.Testing.Platform so it runs the xUnit v3 projects.
`aspire run` starts the SQL Server container, creates both databases, applies the migrations of both, and
then starts `identity-api`. Open the dashboard link it prints to follow the resources.

## Continuous integration

Three workflows run on every pull request to `main`; CI and the workflow lint also run on every push to
`main`. Their jobs are the required checks:

| Check | Workflow | What it does |
|---|---|---|
| `Build and test` | `ci.yml` | Restores in locked mode, checks whitespace formatting, builds and runs the tests with coverage. Results, coverage and failing tests appear in the job summary and as annotations |
| `Conventional commits` | `commits.yml` | Checks every commit in the pull request against the rules in `CLAUDE.md` |
| `zizmor` | `zizmor.yml` | Audits the workflows and `dependabot.yml` for security problems |

`main` is protected by a ruleset: changes arrive through pull requests merged with a merge commit (squash and
rebase are disabled), the three checks must pass, and force pushes and deletion are blocked. No approval is
required, because GitHub doesn't let authors approve their own pull requests.

Dependabot checks NuGet packages, the SDK in `global.json` and the GitHub Actions weekly, in grouped pull
requests, and opens security updates as advisories appear. Actions are pinned to full commit SHAs.

Before pushing, the CI steps can be reproduced locally:

```bash
dotnet restore Matinee.slnx --locked-mode
dotnet format whitespace Matinee.slnx --verify-no-changes --no-restore
dotnet build Matinee.slnx --no-restore
dotnet test --solution Matinee.slnx --no-build
```

## Conventions

- **Packages** are versioned centrally in `Directory.Packages.props`; project files reference them without a
  version. Transitive pinning is on, so a `PackageVersion` entry also pins a package that only arrives
  transitively; that is how `Microsoft.Bcl.Cryptography` is held at a patched version until Aspire requires
  one.
- **Lock files**: every project has a committed `packages.lock.json`. After changing a package version, run
  `dotnet restore Matinee.slnx` and commit the updated lock files; CI restores with `--locked-mode` and
  fails if they are out of date.
- **Analysis** is strict: `AnalysisMode` is `All`, warnings are errors, and SonarAnalyzer.CSharp runs on every
  project.
- **Tests** are named as sentences about behavior, with underscores between words. `tests/.editorconfig`
  relaxes CA1707 and CA1515 for test projects only.
- **Commits** follow [Conventional Commits](https://www.conventionalcommits.org); see `CLAUDE.md` for the
  types and scopes used here. The `Conventional commits` check enforces them, and pull requests are merged
  with merge commits so each commit reaches `main` as written.

## Next

- Add register and login endpoints to Identity.Api, with integration tests against SQL Server.
- Define the first client in `IdentityServerConfiguration`, with its API scopes and API resources, and add the
  login, logout and consent UI.
