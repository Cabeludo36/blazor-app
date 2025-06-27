using Domain;

namespace Application.Features.WeatherForecast;

public class WeatherForecastService : IWeatherForecastService
{
    private readonly IWeatherForecastRepository _repository;

    public WeatherForecastService(IWeatherForecastRepository repository)
    {
        _repository = repository;
    }

    public async Task<WeatherForecastEntity[]> GetForecastsAsync()
    {
        return await _repository.GetForecastsAsync();
    }
}
