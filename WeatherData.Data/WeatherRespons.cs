using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace WeatherData.Data
{
        public class WeatherResponse
        {
            [JsonPropertyName("current_weather")]
            public CurrentWeather? CurrentWeather { get; set; }
        }

        public class CurrentWeather
        {
            [JsonPropertyName("temperature")]
            public double Temperature { get; set; }

            [JsonPropertyName("windspeed")]
            public double Windspeed { get; set; }
        }
}
