# Third-party notices

The [Matinee license](LICENSE) covers original work in this repository.
When redistributing the material below, include the applicable licenses and notices.

## SharedKernel

The adapted portions of the following files in [SharedKernel](src/Shared/SharedKernel/)
retain their [original MIT notice](licenses/SharedKernel-MIT.txt).

- `DomainEventBase.cs`
- `EntityBase.cs`
- `HasDomainEventsBase.cs`
- `IAggregateRoot.cs`
- `IDomainEvent.cs`
- `IDomainEventDispatcher.cs`
- `IDomainEventHandler.cs`
- `IHasDomainEvents.cs`

## Playwright CLI

The [Playwright CLI skill and reference documents](https://github.com/microsoft/playwright/tree/2f0ecd695e14ee0ea228030fe382326150d27805/packages/playwright-core/src/tools/skills/playwright-cli)
are included in [`.agents/skills/playwright-cli/`](.agents/skills/playwright-cli/)
and [`.claude/skills/playwright-cli/`](.claude/skills/playwright-cli/).
Both copies are covered by the [Apache License 2.0](licenses/Apache-2.0.txt)
and the [Playwright NOTICE](licenses/Playwright-NOTICE.txt).

## Aspire CLI

The `dotnet-inspect` instructions in [`.agents`](.agents/skills/dotnet-inspect/SKILL.md)
and [`.claude`](.claude/skills/dotnet-inspect/SKILL.md) match the text bundled
with the [Aspire CLI](https://github.com/microsoft/aspire/blob/v17.0.2/src/Aspire.Cli/Agents/CommonAgentApplicators.cs#L35-L70).
Both copies are covered by the [Aspire MIT license](licenses/Aspire-MIT.txt).

## .NET SDK

The [`.gitignore`](.gitignore) file matches the [.NET SDK 11.0.101 template](https://github.com/dotnet/sdk/blob/v11.0.101/template_feed/Microsoft.DotNet.Common.ItemTemplates/content/Gitignore/.gitignore).
See the [.NET SDK MIT license](licenses/DotNet-SDK-MIT.txt).
