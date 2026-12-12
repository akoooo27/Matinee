# Matinee

My take on the [Movie Reservation System](https://roadmap.sh/projects/movie-reservation-system) project from roadmap.sh.

## Status

Early groundwork:

- **SharedKernel** has domain building blocks, with unit tests.
- **Identity.Api** is the identity service. It stores users with ASP.NET Core Identity through EF Core in
  `UserDb` and runs Duende IdentityServer on top of it. Identity resources and clients are defined in code;
  IdentityServer's operational data (signing keys, persisted grants, server-side sessions) is stored through
  EF Core in `IdentityServerDb`. It serves a Razor Pages shell with a shared layout, a Home page and an Error
  page; nothing routes to the Error page yet. There are no clients and no login UI yet. The Aspire AppHost
  applies the migrations of both databases before starting it.
- **Email**: Identity.Api sends ASP.NET Core Identity's confirmation and password reset emails through
  Resend. Nothing sends them yet, because there are no register or password reset endpoints. In development
  the Resend API token comes from an Azure Key Vault that the AppHost provisions; see [Email](#email).
- GitHub Actions builds and tests every pull request; see [Continuous integration](#continuous-integration).

## Tech stack

- .NET 11 (`net11.0`)
- [Aspire](https://aspire.dev) 17 for local orchestration, with a shared ServiceDefaults project
  (OpenTelemetry, health checks, service discovery, HTTP resilience) and the EF Core migrations integration
  (`Aspire.Hosting.EntityFrameworkCore`, which ships only as previews)
- SQL Server, run as a container by the AppHost
- Azure Key Vault for the development Resend API token, provisioned by the AppHost through Aspire's Azure
  Key Vault hosting integration (`Aspire.Hosting.Azure.KeyVault`)
- [Resend](https://resend.com) and its .NET SDK for transactional email
- EF Core 11 and ASP.NET Core Identity (schema version 3, which includes passkeys)
- Duende IdentityServer 8.1 with the ASP.NET Core Identity integration, in-memory configuration, the EF Core
  operational store and server-side sessions
- Razor Pages for Identity.Api's UI, with Bootstrap 5.3.9 and
  [aspnet-client-validation](https://github.com/haacked/aspnet-client-validation) 0.11.1 for client-side
  validation without jQuery, both restored by LibMan (`Microsoft.Web.LibraryManager.Build`) on build from
  jsDelivr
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
  AppHost/                  Aspire AppHost: SQL Server, the dev Key Vault, the identity API and its migrations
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
| `resend-api-token` | Secret parameter holding the development Resend API token, read from the AppHost's user secrets |
| `key-vault` | Azure Key Vault, provisioned in your Azure subscription when the AppHost starts. It stores `resend-api-token` as the secret `resend-api-token` (child resource `resend-api-token-secret`) |
| `users-db-migrations` | EF Core migrations for Identity.Api's `ApplicationDbContext`. It waits for `users-db` and `key-vault` and applies pending migrations when the AppHost starts |
| `identity-server-db-migrations` | EF Core migrations for Duende's `PersistedGrantDbContext`. It waits for `identity-server-db` and `key-vault` and applies pending migrations when the AppHost starts |
| `identity-api` | `src/identity/Identity.Api`. It references both databases, gets the Resend API token from `key-vault`, waits for both databases and the vault, and starts only after both migration resources have finished |

Start order: `sql-server` with its two databases and `key-vault` first, side by side, then
`users-db-migrations` and `identity-server-db-migrations` once their database and the vault are ready, and
`identity-api` last, once both migration resources have finished.

`identity-api` receives the connection strings as `ConnectionStrings__users-db` and
`ConnectionStrings__identity-server-db`. Code in Identity.Api must request them by these resource names, not
by the database names. It also receives `Resend__ApiToken`, which the AppHost reads from `key-vault` when it
starts the resource.

The migration resources run `dotnet ef` with `identity-api`'s environment, including `Resend__ApiToken`. A
Key Vault secret can only be read once the vault is provisioned, so they wait for `key-vault` too; without
that, a first run fails whenever SQL Server is ready before the vault.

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

## Email

Identity.Api implements ASP.NET Core Identity's `IEmailSender<ApplicationUser>` with the Resend .NET SDK, in
`src/identity/Identity.Api/Email/ResendEmailSender.cs`. It sends the email confirmation link, the password
reset link and the password reset code. Identity passes these values already HTML-encoded, so the sender
inserts them unchanged. Every send carries an idempotency key, so the retries ServiceDefaults adds to every
HTTP client, POST requests included, can't deliver the same email twice.

The settings are in the `Resend` configuration section, and Identity.Api won't start if either is missing:

| Key | Where it comes from |
|---|---|
| `Resend:ApiToken` | The `Resend__ApiToken` environment variable, which the AppHost sets from `key-vault` |
| `Resend:From` | `appsettings.Development.json`. Its domain must be verified in Resend, or Resend rejects every send |

The token is never in the repository. In development it gets to Identity.Api like this:

1. You store it in the AppHost's user secrets as `Parameters:resend-api-token`; see
   [Getting started](#getting-started).
2. When the AppHost starts, Aspire deploys `key-vault` with the token as the secret `resend-api-token`,
   passed to Azure as a secure deployment parameter, so the deployment history doesn't keep it.
3. Once the vault is running, the AppHost reads the secret back and starts `identity-api` with it in
   `Resend__ApiToken`.

Because the token is only checked when Identity.Api starts, `dotnet ef` commands still work without it. This
setup is for development only; production will get its own vault and Resend token through the AppHost.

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
- [Aspire CLI](https://aspire.dev), for `aspire run` and `aspire secret`
- [Azure CLI](https://learn.microsoft.com/cli/azure/install-azure-cli) and an Azure subscription where you are
  Owner, or Contributor and User Access Administrator: the AppHost creates a resource group, the vault and a
  role assignment for you
- A [Resend](https://resend.com) account with a verified sending domain and an API key with sending access

```bash
dotnet tool restore              # dotnet-ef
dotnet build Matinee.slnx
dotnet test --solution Matinee.slnx
```

`dotnet build` also restores Identity.Api's client-side libraries. LibMan reads
`src/identity/Identity.Api/libman.json` and downloads the Bootstrap and aspnet-client-validation files from
jsDelivr into `src/identity/Identity.Api/wwwroot/lib`, so the first build needs network access. LibMan keeps a
copy in its per-user cache for later builds. `wwwroot/lib` is gitignored, so a fresh clone has no client-side
files until it is built. Identity.Api's project file adds the restored files to its static web assets in the
same build, so even the first build serves them.

Before the first `aspire run`, sign in to Azure and give the AppHost its settings:

```bash
az login
az account set --subscription "<subscription-id>"

aspire secret set Azure:SubscriptionId "<subscription-id>"
aspire secret set Azure:Location "<region>"            # for example westeurope
aspire secret set Azure:CredentialSource AzureCli      # optional; uses your az login only
aspire secret set Parameters:resend-api-token          # prompts for the token without showing it

aspire run                                             # finds the AppHost through aspire.config.json
```

`aspire secret set` writes to the AppHost's user secrets, outside the repository. If a setting is missing,
the dashboard asks for it on `aspire run` instead. Without `Azure:ResourceGroup`, Aspire creates a resource
group named `rg-aspire-<app>-<random>` and saves the name. To choose the name, also set `Azure:ResourceGroup`
and `Azure:AllowResourceGroupCreation` to `true`.

The first `aspire run` provisions `key-vault` and gives you the Key Vault Secrets User role on it, which the
AppHost needs to read the token. The new role can take a few minutes to apply, so if the first run fails with
a 403 from Key Vault, restart the AppHost. Later runs reuse the deployment, which Aspire caches in the same
user secrets, token included, and only redeploy when the token or the vault's definition changes. To rotate
the token, set `Parameters:resend-api-token` again. Deleting the resource group leaves the vault
soft-deleted for 90 days with its name reserved; run `az keyvault purge --name <vault>` to reuse the name.

`global.json` opts `dotnet test` into Microsoft.Testing.Platform so it runs the xUnit v3 projects.
`aspire run` provisions `key-vault`, starts the SQL Server container, creates both databases, applies the
migrations of both, and then starts `identity-api`. Open the dashboard link it prints to follow the
resources.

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

`src/identity/Identity.Api/wwwroot/lib` is gitignored, so the build step downloads Identity.Api's client-side
libraries from jsDelivr through LibMan on every run and fails if jsDelivr can't be reached. Dependabot doesn't
update `libman.json`; Bootstrap and aspnet-client-validation are upgraded by hand.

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
- Give production its own Key Vault and Resend API token through the AppHost.
