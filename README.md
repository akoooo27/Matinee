<div align="center">

# 🎬 Matinee

**My take on the [Movie Reservation System](https://roadmap.sh/backend/project-ideas#11-movie-reservation-system) project from roadmap.sh.**

*A matinee is an afternoon screening at the cinema. This is the backend for booking seats at any screening.*

<br/>

[![.NET 11](https://img.shields.io/badge/.NET-11-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/download/dotnet/11.0)
[![Aspire 17](https://img.shields.io/badge/Aspire-17-7455DD?style=for-the-badge)](https://aspire.dev)
[![PostgreSQL](https://img.shields.io/badge/PostgreSQL-4169E1?style=for-the-badge&logo=postgresql&logoColor=white)](https://www.postgresql.org)
[![EF Core 11](https://img.shields.io/badge/EF_Core-11-512BD4?style=for-the-badge)](https://learn.microsoft.com/ef/core/)
[![OpenTelemetry](https://img.shields.io/badge/OpenTelemetry-000000?style=for-the-badge&logo=opentelemetry&logoColor=white)](https://opentelemetry.io)
[![Tests: xUnit v3](https://img.shields.io/badge/tests-xUnit_v3-2EA043?style=for-the-badge)](https://xunit.net)

[![CI](https://img.shields.io/github/actions/workflow/status/akoooo27/Matinee/ci.yml?branch=main&style=for-the-badge&label=CI&logo=githubactions&logoColor=white)](https://github.com/akoooo27/Matinee/actions/workflows/ci.yml)
[![roadmap.sh project 11](https://img.shields.io/badge/roadmap.sh-project_11-FFE600?style=for-the-badge&labelColor=000000)](https://roadmap.sh/backend/project-ideas#11-movie-reservation-system)
[![License: MIT](https://img.shields.io/badge/license-MIT-F7DF1E?style=for-the-badge)](LICENSE)
[![Pull requests: not accepted](https://img.shields.io/badge/pull_requests-not_accepted-555555?style=for-the-badge)](#-contributing)

<br/>

[The challenge](#-the-challenge) •
[What makes it tricky](#-what-makes-it-tricky) •
[Tech stack](#-tech-stack) •
[Project layout](#-project-layout) •
[Getting started](#-getting-started) •
[Testing](#-testing) •
[Continuous integration](#-continuous-integration) •
[License](#-license)

</div>

---

## 🍿 The challenge

> *"Build a system that allows users to reserve movie tickets."*
> — [roadmap.sh](https://roadmap.sh/projects/movie-reservation-system)

In plain words, people sign up, see what's playing on a given day, pick their seats for a showtime and manage their bookings. Admins run the catalog and keep an eye on how the cinema is doing.

```mermaid
mindmap
  root((Matinee))
    Accounts
      Sign up and log in
      Regular users and admins
      The first admin is seeded
      Admins promote other users
    Movies
      Title, description and poster
      Genres
      Showtimes
    Reservations
      Movies and showtimes for a date
      See which seats are free
      Reserve the seats you want
      Cancel upcoming reservations
    Reports
      Every reservation
      Capacity
      Revenue
```

### Who does what

| | 🙋 Moviegoer | 🛡️ Admin |
|---|---|---|
| **Account** | Signs up and logs in | Is seeded first, then promotes other users to admin |
| **Movies** | Browses movies and showtimes for a chosen date | Adds, updates and deletes movies, with title, description, poster and genre, and their showtimes |
| **Seats** | Sees which seats are free and reserves the ones they want | — |
| **Reservations** | Sees their own reservations and cancels upcoming ones | Sees every reservation |
| **Reports** | — | Sees capacity and revenue |

### A moviegoer's evening out

```mermaid
flowchart LR
    A([Pick a date]) --> B[Browse movies<br/>and showtimes]
    B --> C[See which<br/>seats are free]
    C --> D[Choose seats]
    D --> E([Reserve])
    E -. plans changed? .-> F[Cancel before<br/>the showtime]
```

---

## 🧩 What makes it tricky

The listing pages are the easy part. roadmap.sh asks you to think through five harder questions:

| | Question | What it means |
|---|---|---|
| 🪑 | **How do you avoid overbooking?** | A seat can be sold only once, even when two people try to book it at the same moment. |
| 🗓️ | **How do you schedule showtimes?** | Every movie has showtimes, and moviegoers look them up by date. |
| 🧬 | **What does the data model look like?** | Users, movies, genres, showtimes, seats and reservations are all connected. |
| 📊 | **How do you report on reservations?** | Admins see all reservations, capacity and revenue. |
| 🔐 | **Who may do what?** | Everyone signs up and logs in. Only admins manage movies and see reports. |

Overbooking is the heart of it. Whatever the design, this has to hold:

```mermaid
sequenceDiagram
    actor Ana
    actor Ben
    participant C as Cinema backend
    par Ana clicks Reserve
        Ana->>C: Reserve seat F7 for the 19:30 showtime
    and Ben clicks Reserve at the same moment
        Ben->>C: Reserve seat F7 for the 19:30 showtime
    end
    C-->>Ana: Seat F7 is yours
    C-->>Ben: Sorry, seat F7 was just taken
```

---

## 🧰 Tech stack

| Layer | Choice | In short |
|---|---|---|
| **Runtime** | [.NET 11](https://dotnet.microsoft.com/download/dotnet/11.0) and C# | The SDK is pinned to `11.0.101` in `global.json` |
| **Orchestration** | [Aspire 17](https://aspire.dev) | One command starts everything locally and opens the Aspire dashboard |
| **Database** | [PostgreSQL](https://www.postgresql.org) and [EF Core 11](https://learn.microsoft.com/ef/core/) | Aspire's PostgreSQL hosting and the EF Core tools are part of the setup |
| **Domain events** | [MediatR](https://github.com/jbogard/MediatR) contracts | Every domain event is an `INotification` |
| **Observability** | [OpenTelemetry](https://opentelemetry.io) | Logs, traces and metrics from ASP.NET Core, HttpClient, EF Core and Npgsql |
| **Tests** | [xUnit v3](https://xunit.net) and [Shouldly](https://docs.shouldly.org) | Real objects, no mocks, in domain tests |
| **Code quality** | .NET analyzers and SonarAnalyzer | Every warning fails the build |

---

## 📁 Project layout

```text
Matinee/
├── .config/
│   └── dotnet-tools.json           # local .NET tools, such as dotnet-ef
├── .github/
│   ├── workflows/
│   │   └── ci.yml                  # CI: lint, build and test
│   ├── actionlint.yaml             # runner labels actionlint doesn't know yet
│   └── dependabot.yml              # weekly updates for packages, the SDK and actions
├── aspire/
│   ├── AppHost/                    # starts everything locally and opens the Aspire dashboard
│   └── ServiceDefaults/            # telemetry, health checks, resilience, service discovery
├── src/
│   └── shared/
│       └── SharedKernel/           # base types for entities and domain events
├── tests/
│   ├── .editorconfig               # analyzer settings for test projects only
│   └── shared/
│       └── SharedKernel.UnitTests/ # tests for the shared kernel
├── Directory.Build.props           # settings every project shares: net11.0, analyzers
├── Directory.Packages.props        # every package version, in one place
├── global.json                     # pins the .NET SDK version
├── Matinee.slnx                    # the solution
└── SECURITY.md                     # how to report a vulnerability
```

### 🔔 The shared kernel and domain events

Entities record what happened as **domain events**. Something else publishes those events later. The shared kernel provides the building blocks:

| Type | In plain words |
|---|---|
| `EntityBase` | An entity with an `Id` that can raise domain events |
| `HasDomainEventsBase` | Keeps an entity's events, in the order they were raised, until they're cleared |
| `DomainEventBase` | A domain event. The code that raises it says when it occurred. |
| `IDomainEvent` | What every event exposes: the time it occurred. It is also a MediatR `INotification`. |
| `IDomainEventDispatcher` | Hands entities' events to their handlers and clears them |
| `IAggregateRoot` | Marks the entities that are aggregate roots |

```mermaid
sequenceDiagram
    participant Code as Domain code
    participant Entity
    participant Dispatcher as IDomainEventDispatcher
    participant Handlers
    Code->>Entity: Do something
    Entity->>Entity: Register an event, stamped with when it occurred
    Dispatcher->>Entity: Take its events, then clear them
    Dispatcher->>Handlers: Publish each event
```

---

## 🚀 Getting started

**You need**

- The [.NET SDK `11.0.101`](https://dotnet.microsoft.com/download/dotnet/11.0), this exact version, because `global.json` pins it.
- Optionally, the [Aspire CLI](https://aspire.dev) for `aspire run`.

**Then**

```bash
git clone https://github.com/akoooo27/Matinee.git
cd Matinee

dotnet build Matinee.slnx   # build everything
dotnet test                 # run the tests
aspire run                  # start the app and the Aspire dashboard
```

> [!TIP]
> No Aspire CLI? `dotnet run --project aspire/AppHost` does the same thing.
> Either way, the terminal prints a link to the **Aspire dashboard**, where you can see every resource with its logs, traces and metrics.

---

## 🧪 Testing

The tests follow Vladimir Khorikov's [*Unit Testing: Principles, Practices, and Patterns*](https://www.manning.com/books/unit-testing):

- ✍️ **Every test name is a fact**, in plain English, with underscores between the words.
- 🎯 **One behavior per test**, laid out as Arrange, Act and Assert, with a single Act.
- 🧱 **Real objects, no mocks**, for domain code.
- 🔢 **Expected values are literals** taken from the requirement, never computed by the code under test.

```csharp
[Fact]
public void An_event_carries_exactly_the_occurrence_time_it_was_given()
{
    // Arrange
    DateTimeOffset occurredAt = new(2026, 3, 14, 18, 30, 0, TimeSpan.Zero);

    // Act
    SampleEvent sut = new(occurredAt);

    // Assert
    sut.OccurredAt.ShouldBe(new DateTimeOffset(2026, 3, 14, 18, 30, 0, TimeSpan.Zero));
}
```

Run them all with `dotnet test`.

---

## 🔄 Continuous integration

Every pull request to `main` runs two checks on [GitHub Actions](https://github.com/akoooo27/Matinee/actions/workflows/ci.yml), and nothing merges into `main` until both pass.

| Check | What it does |
|---|---|
| **Lint** | Checks whitespace formatting, which the build doesn't, and lints the workflow files with [actionlint](https://github.com/rhysd/actionlint) and [zizmor](https://docs.zizmor.sh) |
| **Build and test** | Restores the packages and audits them for known vulnerabilities, builds in Release with warnings as errors, runs the tests and attaches their results |

The same workflow also runs on every push to `main`, every Monday to catch newly published vulnerabilities, and on demand. [Dependabot](https://docs.github.com/code-security/dependabot) proposes updates for the packages, the SDK and the actions every Monday.

Run the same checks locally before you push:

```bash
dotnet format whitespace Matinee.slnx --verify-no-changes
dotnet restore Matinee.slnx
dotnet build Matinee.slnx --configuration Release --no-restore
dotnet test Matinee.slnx --configuration Release --no-build
actionlint   # brew install actionlint
zizmor .     # brew install zizmor
```

---

## 📐 Conventions

- 📝 Commits follow [Conventional Commits](https://www.conventionalcommits.org/en/v1.0.0/).
- 📦 Package versions live in one place, `Directory.Packages.props`.
- 🚨 Analyzers run in their strictest mode, and warnings are errors. Test projects relax two naming rules in `tests/.editorconfig`.
- 🤖 AI coding agents follow the rules in [`AGENTS.md`](AGENTS.md).

---

## 🤝 Contributing

> [!IMPORTANT]
> This repository is public so that anyone can read it, learn from it and reuse it, but it is a personal project.
> **I don't accept commits or pull requests from anyone else.**
> If you'd like to build on it, fork it. The license allows that.

---

## 📄 License

Matinee is released under the [MIT License](LICENSE).

**In short:** do whatever you like with this code. Use it, copy it, change it, share it, even sell it. The one condition is that you credit me by keeping the copyright notice.

---

## 🙏 Credits

- [roadmap.sh](https://roadmap.sh/backend/project-ideas#11-movie-reservation-system), for the project idea.
- [Ardalis.SharedKernel](https://github.com/ardalis/Ardalis.SharedKernel), which the shared kernel is modeled on.
- Vladimir Khorikov's [*Unit Testing: Principles, Practices, and Patterns*](https://www.manning.com/books/unit-testing), for the way the tests are written.

<div align="center">
<br/>

Made with 🍿 by [akoooo27](https://github.com/akoooo27)

</div>
