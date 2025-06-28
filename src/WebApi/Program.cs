using Application;
using Application.Features.WeatherForecast;

using Infra;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services
    .AppAddDependencies()
    .InfraAddDependencies();

// add cors
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllOrigins",
        builder => builder.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader());
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseCors("AllowAllOrigins");
}

app.UseHttpsRedirection();


app.MapGet("/weatherforecast", async (IWeatherForecastService weatherForecastService) =>
{
    return await weatherForecastService.GetForecastsAsync();
})
.WithName("GetWeatherForecast");

app.Run();

