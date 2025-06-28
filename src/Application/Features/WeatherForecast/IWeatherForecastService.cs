using Domain;

namespace Application.Features.WeatherForecast;

public interface IWeatherForecastService
{
    public Task<WeatherForecastEntity[]> GetForecastsAsync();
    public Task<WeatherForecastEntity[]> GetForecastsApiAsync();
}
