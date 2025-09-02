using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using BlazorTest.Client;
using BlazorTest.Client.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

// Configure HttpClient to point to our API
builder.Services.AddScoped(sp => new HttpClient 
{ 
    BaseAddress = new Uri("http://localhost:5089/") // API base URL
});

// Register our API service
builder.Services.AddScoped<ClientApiService>();

await builder.Build().RunAsync();
