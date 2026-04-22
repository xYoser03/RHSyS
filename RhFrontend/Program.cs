using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using RhFrontend;
using MudBlazor.Services;
using Blazored.LocalStorage; // ← Añadir
using Microsoft.AspNetCore.Components.Authorization; // ← Añadir
using RhFrontend.Auth; // ← Añadir

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddTransient<CustomHttpInterceptor>();

// Configuramos HttpClient con IHttpClientFactory y nuestro Interceptor
builder.Services.AddHttpClient("RhSys.API", client => 
{
    client.BaseAddress = new Uri("http://localhost:5066");
}).AddHttpMessageHandler<CustomHttpInterceptor>();

// Inyectar el HttpClient configurado para que sea el default
builder.Services.AddScoped(sp => sp.GetRequiredService<IHttpClientFactory>().CreateClient("RhSys.API"));
builder.Services.AddMudServices();
builder.Services.AddBlazoredLocalStorage(); // ← Añadir
builder.Services.AddAuthorizationCore(); // ← Añadir
builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthStateProvider>(); // ← Añadir

await builder.Build().RunAsync();
