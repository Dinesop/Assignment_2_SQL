using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace WeatherData.Data
{
    public class WeatherService
    {
        private static readonly HttpClient _http = new();

        public async Task<CurrentWeather?> GetGothenburgWeatherAsync()
        {
            string baseUrl = "https://api.open-meteo.com/v1/forecast?";
            string queryParams = "latitude=57.7089&longitude=11.9746&current_weather=true";

            var response = await _http.GetFromJsonAsync<WeatherResponse>(baseUrl + queryParams);
            return response?.CurrentWeather;
        }

        async Task RekommenderaEfterVädret()
        {
            using var http = new HttpClient();
            string url = "https://api.open-meteo.com/v1/forecast?latitude=57.7089&longitude=11.9746&current_weather=true";

            var weather = await http.GetFromJsonAsync<WeatherApiDto>(url);
            double temp = weather?.CurrentWeather.Temperature ?? 0;

        }

        public record WeatherApiDto([property: JsonPropertyName("current_weather")] CurrentWeatherDto CurrentWeather);

        public record CurrentWeatherDto([property: JsonPropertyName("temperature")] double Temperature);
    }
}
