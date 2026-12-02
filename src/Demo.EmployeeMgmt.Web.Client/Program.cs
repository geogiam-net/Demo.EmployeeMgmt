using Demo.EmployeeMgmt.Web.Client;
using MudBlazor.Services;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Services.AddMudServices();
builder.Services.AddEmployeeMgmtClientServices(builder.Configuration);

await builder.Build().RunAsync();