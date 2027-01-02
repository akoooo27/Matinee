# Matinee frontend architecture

Accepted for .NET 11.0.1 (SDK 11.0.101), Aspire 17.0.2 and MudBlazor 9.17.0.

## Decision

Use **one standalone Blazor WebAssembly application**. Keep customer and administrator
workflows in separate feature folders as they arrive. Today [Home](../src/Web/Matinee.Web/Features/Home.razor)
is the only routed component. It needs no server data. See [Run locally](../README.md#run-locally).

SPA navigation means the router can replace a page without reloading the document. It says
little about where a click runs. In standalone WebAssembly the browser downloads .NET, the
assemblies and assets, then runs the components locally. There is no per-component
`@rendermode` or prerender pass. A Blazor Web App instead has an ASP.NET Core host and can
choose [render modes](https://learn.microsoft.com/aspnet/core/blazor/components/render-modes?view=aspnetcore-11.0)
for the route tree or individual components.

| Option | What the user experiences | What Matinee would operate |
| --- | --- | --- |
| **Standalone WebAssembly** | The first render waits for the runtime and assemblies. Caching helps revisits. UI events run locally. | Static assets plus future HTTP APIs. No per-tab server state. Debug and test in a browser. |
| Web App with Interactive WebAssembly | [Prerendering](https://learn.microsoft.com/aspnet/core/blazor/components/prerender?view=aspnetcore-11.0) can show useful HTML earlier. Interaction still waits for WebAssembly. | A host and client project. Coordinate DI, data loading and state transfer across both renders or disable prerendering. |
| Interactive Server | Small initial download. Events wait for the network. A disconnect can interrupt an operation. | Server debugging and service discovery are convenient. Each tab has a [SignalR circuit](https://learn.microsoft.com/aspnet/core/blazor/host-and-deploy/server/?view=aspnetcore-11.0) with memory, reconnect and scale-out costs. |
| Interactive Auto | Usually Server on the first visit, then WebAssembly on later visits. A mounted component stays where it started. | Support both execution paths, service registrations, state lifetimes and test environments. |
| Static SSR or mixed pages | Fast HTML. Enhanced navigation can update the document, but static components cannot handle Blazor events. | Interactive islands require deliberate provider placement. There are no content-only pages here. |

We expect repeated interaction with listings and seat selections. A user's network should
affect fetching and committing data, while highlighting a seat can stay local. Losing a
connection still prevents booking. There is little useful HTML to send ahead of the app
today. Revisit prerendering if measurements on target phones show unacceptable time to
useful listings. Reconsider Server for a low-latency, managed environment with constrained
clients. Auto earns its complexity only if both fast initial interaction and local execution
are essential.

## Implemented boundaries

`src/Web/Matinee.Web` mirrors the solution's `/src/Web/` folder alongside `Services` and
`Shared`. It names the delivery platform. `Frontend` would cover other client platforms and
`Apps` could also describe the APIs. Neither distinction is needed here.

- **Build.** `Matinee.Web` has no project references. The browser depends on the WebAssembly
  runtime and MudBlazor. The private Gateway package supplies the run command. Both APIs
  still reference [ServiceDefaults](../aspire/ServiceDefaults/ServiceDefaults.csproj), which
  requires ASP.NET Core, EF instrumentation and Npgsql. Keep it, `SharedKernel`, service
  projects, domain types and persistence out of the client.
- **Run.** The [AppHost](../aspire/AppHost/AppHost.cs) starts `web` by project path with
  [AddDotnetProject](https://aspire.dev/integrations/frameworks/dotnet/dotnet-host/).
  The browser requests the shell and assets from the Gateway. There are no outgoing API
  calls, service references or startup waits. Use the dashboard HTTPS URL from the selected
  [launch profile](https://aspire.dev/integrations/dotnet/launch-profiles/). Isolated runs
  remap ports. The browser uses the document's origin.
- **Observe.** The [.NET 11 Gateway](https://learn.microsoft.com/aspnet/core/blazor/debug?view=aspnetcore-11.0#blazor-webassembly-gateway)
  replaces the older standalone development server. Its [host](https://github.com/dotnet/aspnetcore/blob/v11.0.1/src/Components/Gateway/src/BlazorGateway.cs)
  supplies development readiness (`/health`), liveness (`/alive`) and OpenTelemetry.
  Aspire checks readiness and receives host logs, metrics and HTTP traces. The
  [defaults](https://github.com/dotnet/aspnetcore/blob/v11.0.1/src/Components/Gateway/src/BlazorGatewayOptions.cs)
  exclude probe paths from tracing. Only a browser check proves WebAssembly started.
  Browser console messages and component events stay in the browser.
- **Assets.** [index.html](../src/Web/Matinee.Web/wwwroot/index.html) uses the SDK's
  [asset placeholders and import map](https://learn.microsoft.com/aspnet/core/blazor/fundamentals/static-files?view=aspnetcore-11.0).
  Keep the framework error UI hidden until an unhandled failure. The Gateway can return
  the shell with HTTP 200 for unknown non-file paths. The router then displays its built-in
  fallback. There is no catch-all page.
- **Components.** [MudBlazor 9.17.0](https://github.com/MudBlazor/MudBlazor/releases/tag/v9.17.0)
  includes the [.NET 11 target introduced in 9.14](https://github.com/MudBlazor/MudBlazor/releases/tag/v9.14.0).
  Follow the [installation guide](https://mudblazor.com/getting-started/installation).
  Register `AddMudServices` once. Load the package CSS and JS locally. Put one theme and
  popover provider in the interactive [layout](../src/Web/Matinee.Web/Layout/MainLayout.razor).
  Add dialog and snackbar providers there when those features are used. Keep the default
  theme and font stack. `MudText` renders a semantic `h1` with normal body typography so
  [navigation focus](https://learn.microsoft.com/aspnet/core/blazor/fundamentals/routing?view=aspnetcore-11.0#focus-an-element-on-navigation)
  has a target.

## Direction as features arrive

One maintainer can ship both audiences together and test one shell. Grouping all pages,
services and models by technical type would scatter each workflow across the project.
Keep most changes local to a feature. These paths illustrate future responsibilities.

```text
src/Web/Matinee.Web/
  Features/
    Home.razor
    Customer/
      Movies/         Browse.razor, MovieCard.razor, MoviesClient.cs, response records
      Showtimes/      screening selection
      Reservations/   seat selection, draft state, submission and conflict handling
    Admin/
      Screenings/     editing and scheduling
  Layout/             app providers and any audience-specific layouts
  Components/         presentation reused by multiple features
```

Folders keep navigation and workflows distinct but enforce no compilation boundary and
save no download bytes. Extract an assembly when compiler isolation or measured lazy
loading benefits justify it. Split applications if releases or rollback must be independent,
or if admin dependencies keep customers above a measured download budget. That buys
separate bundles at the cost of two startup paths, test matrices and deployments. A Razor
Class Library makes sense when two clients actually share components or a theme.

### Example of a reservation

1. Let the routed component own the request. Put shareable filters in the URL. Pass results
   to child components as parameters and accept selections via `EventCallback`. Reload
   parameter-dependent data in `OnParametersSetAsync`. Cancel superseded reads on changes
   or disposal and ignore stale completions. Render loading, empty, failure and success
   explicitly. Blazor normally rerenders after an awaited event handler.
2. Keep tentative seats in component state. Move the draft into a service owned by the
   reservation feature only if it must span pages. In [browser DI](https://learn.microsoft.com/aspnet/core/blazor/fundamentals/dependency-injection?view=aspnetcore-11.0#service-lifetime),
   a normal scoped registration lives for the app instance. Clear drafts deliberately.
   Refresh loses memory. Persist only intentional preferences locally and reload bookings
   from the API.
3. Add a feature-specific [HTTP client](https://learn.microsoft.com/aspnet/core/blazor/call-web-api?view=aspnetcore-11.0)
   when a service publishes a contract. Use transport records or generated types from the
   owner's schema. Availability is a snapshot. The backend checks current inventory and
   price and commits atomically. If two people request A7 for the same screening, test for
   one committed booking and one conflict. Refresh availability on conflict. If a response
   is lost, reconcile with the server before retrying a write.

### When integration is needed

- Matinee will route browser API calls through **Duende BFF**. When the first workflow
  needs it, have the ASP.NET Core BFF [serve the SPA at the same origin](https://docs.duendesoftware.com/bff/architecture/ui-hosting/).
  Use relative paths in the browser. Give the BFF the Aspire service references so it
  can resolve backend addresses and [proxy API requests](https://docs.duendesoftware.com/bff/fundamentals/apis/remote/).
  The components continue to execute in WebAssembly.
- Keep the BFF as the single route to backend APIs. Adding
  [Aspire Blazor hosting](https://aspire.dev/integrations/dotnet/blazor-hosting/)
  would duplicate proxy configuration. Revisit this experimental integration
  (`ASPIREBLAZOR001` in Aspire 17.0.2) if a specific need such as
  [client telemetry](https://aspire.dev/dashboard/enable-browser-telemetry/blazor-webassembly/)
  justifies it without exposing another route to the APIs.
- Process environment variables do not automatically configure WebAssembly. Treat everything in
  [client configuration](https://learn.microsoft.com/aspnet/core/blazor/fundamentals/configuration?view=aspnetcore-11.0)
  under `wwwroot` as public. No settings files are needed yet.
- Use [OnInitializedAsync](https://learn.microsoft.com/aspnet/core/blazor/components/lifecycle?view=aspnetcore-11.0)
  for work independent of parameters. Wait for `OnAfterRenderAsync(firstRender)` before
  attaching DOM behavior. Dispose subscriptions and JS modules.
  Prefer MudBlazor parameters and responsive layout primitives, then isolated `.razor.css`
  for local styles. Check keyboard operation, labels, focus and narrow viewports. Handle
  expected HTTP failures inline. Add an error boundary where a failed subtree can recover.
- Serve the published `wwwroot` over HTTPS with the correct WASM
  MIME type, compression and SPA fallback for page URLs. Keep API and missing asset
  requests out of fallback. Revalidate HTML and unversioned MudBlazor assets, cache
  fingerprinted assets and release matching files together. Measure a trimmed
  [Release publish](https://learn.microsoft.com/aspnet/core/blazor/performance/app-download-size?view=aspnetcore-11.0)
  before considering lazy loading or AOT.
- For now, open and refresh `/`, inspect the Network and Console panels and check that
  only the home sentence appears. Add [component tests](https://learn.microsoft.com/aspnet/core/blazor/test?view=aspnetcore-11.0)
  for state transitions, integration tests for API contracts and concurrency, and Playwright
  coverage for real user journeys and interop. A dedicated test project for one string
  would miss the runtime and asset failures that matter today.
