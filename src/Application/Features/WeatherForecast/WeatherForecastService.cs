using System.Net.Http.Json;

using Domain;

namespace Application.Features.WeatherForecast;

public class WeatherForecastService : IWeatherForecastService
{
    private readonly IWeatherForecastRepository _repository;
    private readonly IHttpClientFactory _httpClientFactory;

    public WeatherForecastService(IWeatherForecastRepository repository, IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
        _repository = repository;
    }

    public async Task<WeatherForecastEntity[]> GetForecastsApiAsync()
    {
        using var client = _httpClientFactory.CreateClient("webapi");

        var weather = await client.GetFromJsonAsync<WeatherForecastEntity[]>($"weatherforecast");

        return weather ?? Array.Empty<WeatherForecastEntity>();
    }

    public async Task<WeatherForecastEntity[]> GetForecastsAsync()
    {
        return await _repository.GetForecastsAsync();
    }
}
