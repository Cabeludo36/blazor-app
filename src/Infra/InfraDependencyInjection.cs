using Application.Features.WeatherForecast;
using Infra.Repositorys;
using Microsoft.Extensions.DependencyInjection;

namespace Infra;

public static class InfraDependencyInjection
{
    public static IServiceCollection InfraAddDependencies(this IServiceCollection services)
    {
        services.AddHttpClient("webapi", (serviceProvider, client) =>
        {
            client.BaseAddress = new Uri("http://localhost:5194");
        });
        
        // Register your application services here
        // Example: services.AddScoped<IMyService, MyService>();
        services.AddScoped<IWeatherForecastRepository, WeatherForecastRepository>();
        return services;
    }
}
