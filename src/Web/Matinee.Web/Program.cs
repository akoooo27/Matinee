using Matinee.Web;

using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

using MudBlazor.Services;

WebAssemblyHostBuilder builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.Services.AddMudServices();

await builder.Build().RunAsync();
