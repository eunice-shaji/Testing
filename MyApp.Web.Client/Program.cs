using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MyApp.Services;
using MyApp.Shared.Services;
using MyApp.Web.Client.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Services.AddScoped<IValidationService, ValidationService>();

// Add device-specific services used by the MyApp.Shared project
builder.Services.AddSingleton<IFormFactor, FormFactor>();

await builder.Build().RunAsync();
