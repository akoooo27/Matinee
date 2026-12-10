# Matinee

My take on the [Movie Reservation System](https://roadmap.sh/projects/movie-reservation-system) project from roadmap.sh.

## Status

Early groundwork. The solution has a shared kernel of domain building blocks with unit tests, and an Aspire
AppHost that does not orchestrate any services yet. There are no domain services, databases or CI pipelines
so far.

## Tech stack

- .NET 11 (`net11.0`)
- [Aspire](https://aspire.dev) 17 for local orchestration, with a shared ServiceDefaults project
  (OpenTelemetry, health checks, service discovery, HTTP resilience)
- MediatR.Contracts for the domain event contract
- xUnit v3 on Microsoft.Testing.Platform, with Shouldly for assertions

## Repository layout

```text
aspire/
  AppHost/                  Aspire AppHost (no resources declared yet)
  ServiceDefaults/          Shared service wiring: OpenTelemetry, health checks, service discovery, resilience
src/
  shared/SharedKernel/      Domain building blocks shared by future services
tests/
  shared/SharedKernel.Tests/
Directory.Build.props       Target framework and analyzer settings for every project
Directory.Packages.props    Central package versions
Matinee.slnx                Solution
aspire.config.json          Points the Aspire CLI at the AppHost
dotnet-tools.json           Local tools (dotnet-ef)
global.json                 Selects Microsoft.Testing.Platform as the test runner
```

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

- .NET 11 SDK
- [Aspire CLI](https://aspire.dev) (optional, for `aspire run`)

```bash
dotnet tool restore              # dotnet-ef
dotnet build Matinee.slnx
dotnet test --solution Matinee.slnx
aspire run                       # finds the AppHost through aspire.config.json
```

`global.json` opts `dotnet test` into Microsoft.Testing.Platform so it runs the xUnit v3 projects. While the
AppHost declares no resources, `aspire run` has nothing to orchestrate beyond the dashboard.

## Conventions

- **Packages** are versioned centrally in `Directory.Packages.props`; project files reference them without a
  version.
- **Analysis** is strict: `AnalysisMode` is `All`, warnings are errors, and SonarAnalyzer.CSharp runs on every
  project.
- **Tests** are named as sentences about behavior, with underscores between words. `tests/.editorconfig`
  relaxes CA1707 and CA1515 for test projects only.
- **Commits** follow [Conventional Commits](https://www.conventionalcommits.org); see `CLAUDE.md` for the
  types and scopes used here.

## Next

An Identity service: ASP.NET Core Identity and Duende IdentityServer on SQL Server, orchestrated by the
AppHost.
