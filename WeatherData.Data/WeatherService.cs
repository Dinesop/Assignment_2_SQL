using Assignment_2_SQL;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using static System.Net.WebRequestMethods;

namespace WeatherData.Data
{
    public class WeatherService
    {
        public static async Task CheckWeather(WeatherDataPointDbContext _db)
        {
            using var http = new HttpClient();
            string url = "https://api.open-meteo.com/v1/forecast?latitude=57.7089&longitude=11.9746&current=temperature_2m,relative_humidity_2m";

            try
            {
                var weatherDataPoint = new WeatherDataPoint();
                var existingReading = new HashSet<(string?, DateTime, double, double)>();
                var errors = new List<string>();

                var response = await http.GetAsync(url);
                response.EnsureSuccessStatusCode();
                //response = response?.CurrentWeather;

                var json = await response.Content.ReadFromJsonAsync<WeatherApiDto>();
                var current = json?.CurrentWeather;

                if (current is null)
                {
                    Console.WriteLine("Svaret innehöll ingen current-data.");
                    return;
                }

                string stationName = "Göteborg OpenMeteo";
                double temperature = current.Temperature;
                double humidity = current.Humidity;
                string rawTimeStamp = current.Time;

                try
                {
                    existingReading = _db.WeatherDataPoints
                           .AsEnumerable()
                           .Select(w => (w.StationName.ToUpper(), w.Timestamp, w.Temperature, w.Humidity))
                           .ToHashSet();
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine($"Database query error: {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed to load existing weather readings: {ex.Message}");
                    throw;
                }

                // Validera Timestamp
                if (!DateTime.TryParse(rawTimeStamp, out DateTime timeStamp))
                {
                    errors.Add($"Ogiltlig tidsstämpel: {rawTimeStamp}");
                }

                // Validera Temperature
                if (temperature < -100 || temperature > 100)
                {
                    errors.Add($"Tmperatur utanför gränsvärden: {temperature}");
                }

                // Validera Humiditet
                if (humidity < 0 || humidity > 100)
                {
                    errors.Add($"Humiditet utanför gränsvärden: {humidity}");
                }

                // Validera dubbletter - EXECUTE ASYNC relevant?
                if (existingReading.Contains((stationName.ToUpper(), timeStamp, temperature, humidity)))
                {
                    errors.Add($"Läsningen från station {stationName} vid tidpunkt {rawTimeStamp} finns redan.");
                }

                if (errors.Any()) return;

                _db.WeatherDataPoints.Add(new WeatherDataPoint
                {
                    StationName = stationName,
                    Timestamp = timeStamp,
                    Temperature = temperature,
                    Humidity = humidity,
                    DataSource = "Open-Meteo API"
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
        public record CurrentWeatherDto(
            [property: JsonPropertyName("time")] string? Time,
            [property: JsonPropertyName("temperature_2m")] double Temperature,
            [property: JsonPropertyName("relative_humidity_2m")] double Humidity);


    }
}
