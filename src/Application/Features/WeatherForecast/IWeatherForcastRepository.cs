using Domain;

namespace Application.Features.WeatherForecast;

public interface IWeatherForecastRepository 
{
    public Task<WeatherForecastEntity[]> GetForecastsAsync();
}
