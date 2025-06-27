using Application.Features.WeatherForecast;
using Microsoft.Extensions.DependencyInjection;

namespace Application;

public static class AppDependencyInjection
{
    public static IServiceCollection AppAddDependencies(this IServiceCollection services)
    {
        // Register your application services here
        // Example: services.AddScoped<IMyService, MyService>();
        services.AddScoped<IWeatherForecastService, WeatherForecastService>();
        return services;
    }
}
