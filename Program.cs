using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using PixelBox;
using PixelBox.Interop;
using PixelBox.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

// Register PixelBox Application Services & Interop Wrappers
builder.Services.AddScoped<IImageStateService, ImageStateService>();
builder.Services.AddScoped<ICommandHistoryManager, CommandHistoryManager>();
builder.Services.AddScoped<IExportService, ExportService>();
builder.Services.AddScoped<CanvasInterop>();

await builder.Build().RunAsync();
