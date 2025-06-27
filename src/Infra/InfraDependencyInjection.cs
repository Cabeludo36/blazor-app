using Application.Features.WeatherForecast;
using Infra.Repositorys;
using Microsoft.Extensions.DependencyInjection;

namespace Infra;

public static class InfraDependencyInjection
{
    public static IServiceCollection InfraAddDependencies(this IServiceCollection services)
    {
        // Register your application services here
        // Example: services.AddScoped<IMyService, MyService>();
        services.AddScoped<IWeatherForecastRepository, WeatherForecastRepository>();
        return services;
    }
}
