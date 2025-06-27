using Application.Features.WeatherForecast;
using Domain;

namespace Infra.Repositorys;

public class WeatherForecastRepository : IWeatherForecastRepository
{

    public WeatherForecastRepository()
    {
    }


    public async Task<WeatherForecastEntity[]> GetForecastsAsync()
    {
        // Simulate asynchronous data fetching
        await Task.Delay(5000);

        var startDate = DateOnly.FromDateTime(DateTime.Now);
        var summaries = new[] { "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching" };
        var forecasts = Enumerable.Range(1, 5).Select(index => new WeatherForecastEntity
        {
            Date = startDate.AddDays(index),
            TemperatureC = Random.Shared.Next(-20, 55),
            Summary = summaries[Random.Shared.Next(summaries.Length)]
        }).ToArray();

        return forecasts;
 
    }
}