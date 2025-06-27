using Application;
using Infra;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Services
    .AppAddDependencies()
    .InfraAddDependencies();

await builder.Build().RunAsync();
