# Matinee

[![CI on main](https://github.com/akoooo27/Matinee/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/akoooo27/Matinee/actions/workflows/ci.yml)

Matinee is my implementation of the [Movie Reservation System](https://roadmap.sh/projects/movie-reservation-system)
from roadmap.sh. I'm building a backend in C# and .NET 11 for browsing showtimes, choosing seats and managing reservations.

**Early development.** You can build the shared domain library and run its unit tests today.
The booking API and database are still planned. There is no running service or production deployment.

## What's implemented

The [solution](sculpin.slnx) contains two projects.

- [SharedKernel](src/Shared/SharedKernel/) defines base types for entities and domain events,
  a marker for aggregate roots, and interfaces for handling and dispatching events.
- [SharedKernel.UnitTests](tests/SharedKernel.UnitTests/) uses xUnit v3 and Shouldly to check
  event timestamps, registration, isolation between entities and clearing of pending events.

The shared kernel keeps domain events independent of the future API and database.
In [`HasDomainEventsBase`](src/Shared/SharedKernel/HasDomainEventsBase.cs), only the entity can register
an event. Callers can read pending events and clear them explicitly.
A [unit test](tests/SharedKernel.UnitTests/HasDomainEventsBaseTests.cs) checks that callers cannot
bypass the entity's rules by adding events directly to the collection.

## Build and test

Install Git and the [.NET SDK 11.0.101](https://dotnet.microsoft.com/en-us/download/dotnet/11.0).
[`global.json`](global.json) requires that exact SDK and selects Microsoft.Testing.Platform.
The tests run without a database, containers or credentials.

Run these commands in Bash or Zsh. The `-P` flag resolves symbolic links so the build and analyzers
use the same path. Inside the repository, `dotnet --version` should print `11.0.101`.

```bash
git clone https://github.com/akoooo27/Matinee.git
cd -P Matinee
dotnet --version
dotnet restore sculpin.slnx --locked-mode
dotnet build sculpin.slnx --configuration Release --no-restore
dotnet test \
  --project tests/SharedKernel.UnitTests/SharedKernel.UnitTests.csproj \
  --configuration Release \
  --no-build \
  --results-directory "$PWD/TestResults" \
  -- \
  --minimum-expected-tests 7 \
  --fail-skips on \
  --report-xunit-trx \
  --report-xunit-trx-filename SharedKernel.UnitTests.trx \
  --coverage \
  --coverage-output-format cobertura \
  --coverage-output SharedKernel.UnitTests.cobertura.xml
test -s TestResults/SharedKernel.UnitTests.trx
git diff --exit-code -- '**/packages.lock.json'
```

Expect seven passing tests. The runner writes `SharedKernel.UnitTests.trx` and
`SharedKernel.UnitTests.cobertura.xml` to `TestResults/`.
Keep `--minimum-expected-tests 7` after `--` so the test module enforces the minimum
and reports discovery failures. A skipped test also fails the run.

## Pull request checks

Every pull request into `main` must be up to date and pass both jobs in the [CI workflow](.github/workflows/ci.yml).

- **Build and test** runs the Release build and tests above. [Central package versions](Directory.Packages.props)
  and the two committed NuGet lock files keep dependency resolution reproducible.
  The [build settings](Directory.Build.props) treat compiler and analyzer warnings as errors.
  The [C# style rules](.editorconfig) enforce formatting, explicit local types, braces and file-scoped namespaces.
  CI adds `--report-gh` for failure annotations and a job summary with test results and coverage.
  The `unit-test-results` artifact keeps both reports for seven days. Coverage has no minimum threshold.
- **Workflow lint** checks GitHub Actions syntax, shell scripts and workflow security.
  To run it locally, put [actionlint 1.7.12](https://github.com/rhysd/actionlint/releases/tag/v1.7.12),
  [ShellCheck](https://github.com/koalaman/shellcheck#installing) and
  [zizmor 1.33.1](https://github.com/zizmorcore/zizmor/releases/tag/v1.33.1) on your `PATH`.
  Run these commands from the repository root. When ShellCheck is available, actionlint runs it automatically.

```bash
shellcheck --version
actionlint
zizmor --offline --min-severity medium .github/workflows
```

The [C# coding guide](docs/coding-style.md) covers conventions that require human review,
including named arguments and Arrange, Act and Assert comments.
GitHub's CodeQL default setup scans C# and GitHub Actions separately. Its findings are advisory.
[Dependabot](.github/dependabot.yml) checks NuGet packages, GitHub Actions and the SDK every Monday.
I review and merge dependency updates manually.

## Planned work

- Model movies, screenings and seat availability.
- Let customers sign in, reserve seats and cancel upcoming reservations.
  If two customers request seat A7 for the same screening at the same time, only one booking should succeed.
- Give administrators tools to manage showtimes and review occupancy and revenue.

## Contributions and security

I maintain Matinee as a personal portfolio project. Issue creation is limited to collaborators.
I accept pull requests only from my own branches and Dependabot. Forks and reuse are welcome.

Please follow the [security policy](SECURITY.md) to report suspected vulnerabilities privately.

## License

You may use, modify, and distribute Matinee under the [MIT License](LICENSE), including for commercial purposes.
Keep the copyright and permission notices with all copies or substantial portions of the software.

See [third-party notices](THIRD-PARTY-NOTICES.md) for the licenses that apply to adapted code and bundled files.
