using Serilog;

namespace EmergentApiTest.Extensions;

public static class ConfigExtension
{
    public static void AddLogging(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSerilog((serviceProvider, lc) => lc
            .ReadFrom.Configuration(configuration)
            .ReadFrom.Services(serviceProvider)
        );
    }
}