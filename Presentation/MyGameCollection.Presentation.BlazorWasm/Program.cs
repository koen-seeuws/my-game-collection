using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;
using MyGameCollection.Presentation.BlazorWasm.Security;
using MyGameCollection.Presentation.BlazorWasm.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

// The API is served by the same host as the app, which also holds the login cookie the browser sends along.
builder.Services.AddScoped(_ => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Services.AddApiServices();

// Who is signed in, asked once from the API when the app starts.
builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<CurrentUser>();
builder.Services.AddScoped<AuthenticationStateProvider, ApiAuthenticationStateProvider>();

builder.Services.AddMudServices();

await builder.Build().RunAsync();
