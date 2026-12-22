using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using EventEase;
using EventEase.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddSingleton<EventService>();
builder.Services.AddSingleton<BrowserStorage>();
builder.Services.AddSingleton<UserSessionService>();
builder.Services.AddSingleton<RegistrationService>();

var host = builder.Build();

// Restore the saved session and registrations before the first page renders.
await host.Services.GetRequiredService<UserSessionService>().InitializeAsync();
await host.Services.GetRequiredService<RegistrationService>().InitializeAsync();

await host.RunAsync();
