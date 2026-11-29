using Assignment_2_SQL;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Configuration;
using Spectre.Console;
using System.Drawing;
using System.Text.Json;
using System.Text.Json.Serialization;
using WeatherData.ConsoleApp;
using WeatherData.Data;
using static System.Net.WebRequestMethods;

var config = new ConfigurationBuilder()
.AddJsonFile("appsettings.json", optional: true)
.AddUserSecrets<Program>()
.Build();

var options = new DbContextOptionsBuilder<WeatherDataPointDbContext>()
.UseSqlServer(config.GetConnectionString("DefaultConnection")).Options;

using var _db = new WeatherDataPointDbContext(options);

var readingCheck = _db.WeatherDataPoints
    .First();

//Console.WriteLine($"Verifierat: {readingCheck.StationName} har temperatur {readingCheck.Temperature} °C vid tidpunkt {readingCheck.Timestamp}");

await CheckWeather(_db);

//Menu.MenuChoice(_db);


async Task CheckWeather(WeatherDataPointDbContext _db)
{
    using var http = new HttpClient();
    string url = "https://api.open-meteo.com/v1/forecast?latitude=57.7089&longitude=11.9746&current=temperature_2m,relative_humidity_2m";
        
    try
    {
        var response = await http.GetAsync(url);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadFromJsonAsync<WeatherApiDto>();
        var current = json?.CurrentWeather;

        if (current is null)
        {
            Console.WriteLine("Svaret innehöll ingen current-data.");
            return;
        }

        _db.WeatherDataPoints.Add(new WeatherDataPoint
        {
            StationName = "Göteborg OpenMeteo",
            Timestamp = DateTime.Parse(current.Time!),
            Temperature = current.Temperature,
            Humidity = current.Humidity,
            DataSource = "Open-Meteo"
        });

        await _db.SaveChangesAsync();
        Console.WriteLine($"Sparade {current.Temperature} °C och {current.Humidity} % fuktighet i Göteborg.");
    }
    catch (HttpRequestException ex)
    {
        // Servern nere, DNS-fel, internet saknas osv.
        Console.WriteLine($"Nätverksfel vid hämtning: {ex.Message}");
    }
    catch (TaskCanceledException)
    {
        // Timeout – HttpClient kastar detta när anropet tog för lång tid
        Console.WriteLine("Anropet tog för lång tid (timeout).");
    }
    catch (JsonException ex)
    {
        Console.WriteLine($"Kunde inte tolka svaret: {ex.Message}");
    }

}

public record WeatherApiDto([property: JsonPropertyName("current")] CurrentWeatherDto CurrentWeather);

//public record CurrentWeatherDto([property: JsonPropertyName("temperature")] double Temperature);
public record CurrentWeatherDto(
    [property: JsonPropertyName("time")] string? Time, 
    [property: JsonPropertyName("temperature_2m")] double Temperature, 
    [property: JsonPropertyName("relative_humidity_2m")] double Humidity);







