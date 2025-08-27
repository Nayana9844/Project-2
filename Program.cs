using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using WeatherApp;
using WeatherApp.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Blazored.LocalStorage;
using WeatherApp.Models;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Add LocalStorage for token management
builder.Services.AddBlazoredLocalStorage();

// Add Authentication
builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthStateProvider>();

// Add Services
builder.Services.AddScoped<IWeatherService, WeatherService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IGoogleAuthService, GoogleAuthService>();

// Add Authorization
builder.Services.AddAuthorizationCore();

// Register the handler
builder.Services.AddScoped<CustomAuthorizationMessageHandler>();

// Register HttpClient for FavouritesService with the handler
builder.Services.AddHttpClient<FavouritesService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:5001/"); // Use your API base URL
})
.AddHttpMessageHandler<CustomAuthorizationMessageHandler>();

// Add a default HttpClient for other services
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("https://localhost:5001/") });

await builder.Build().RunAsync(); 