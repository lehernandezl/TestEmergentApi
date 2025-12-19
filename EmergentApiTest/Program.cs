using EmergentApiTest.Extensions;
using FastEndpoints;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    Log.Information("Starting Test Emergent Web API");
    var builder = WebApplication.CreateBuilder(args);
    var configuration = builder.Configuration;

    builder.Services.AddLogging(configuration);
    builder.Services.AddFastEndpoints();

    var app = builder.Build();
    
    app.UseFastEndpoints();
    app.UseSerilogRequestLogging();
    await app.RunAsync();
}
catch (Exception e)
{
    Log.Fatal("An unhandled exception occurred during bootstrapping: {Message}", e.Message);
}
