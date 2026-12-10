# Matinee

My take on the [Movie Reservation System](https://roadmap.sh/projects/movie-reservation-system) project from roadmap.sh.

## Status

Early groundwork:

- **SharedKernel** has domain building blocks, with unit tests.
- **Identity.Api** is the skeleton of the identity service. The Aspire AppHost runs it against SQL Server. It
  maps only the default endpoints so far. ASP.NET Core Identity and Duende IdentityServer are referenced but
  not wired up yet.
- GitHub Actions builds and tests every pull request; see [Continuous integration](#continuous-integration).

## Tech stack

- .NET 11 (`net11.0`)
- [Aspire](https://aspire.dev) 17 for local orchestration, with a shared ServiceDefaults project
  (OpenTelemetry, health checks, service discovery, HTTP resilience)
- SQL Server, run as a container by the AppHost
- EF Core 11, ASP.NET Core Identity and Duende IdentityServer 8 (referenced by Identity.Api, not yet used)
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
  AppHost/                  Aspire AppHost: SQL Server and the identity API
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
| `identity-server-db` | Database `IdentityServerDb` on `sql-server`, for the IdentityServer configuration and operational stores |
| `identity-api` | `src/identity/Identity.Api`. It references both databases and waits for both before starting |

`identity-api` receives the connection strings as `ConnectionStrings__users-db` and
`ConnectionStrings__identity-server-db`. Code in Identity.Api must request them by these resource names, not
by the database names.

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
`aspire run` starts the SQL Server container, creates both databases, and then starts `identity-api`. Open
the dashboard link it prints to follow the resources.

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

- Store users in `UserDb` with ASP.NET Core Identity through EF Core.
- Keep Duende IdentityServer's configuration and operational stores in `IdentityServerDb` through EF Core.
