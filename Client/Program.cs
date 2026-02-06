using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Client;
using Client.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Configure HttpClient with API base address
// For development, use localhost. For production, configure the API URL
var apiBaseAddress = builder.Configuration["ApiBaseAddress"] ?? "https://localhost:7153/";
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(apiBaseAddress) });

// Register Services
builder.Services.AddScoped<ApiService>();
builder.Services.AddScoped<AppStateService>();

await builder.Build().RunAsync();