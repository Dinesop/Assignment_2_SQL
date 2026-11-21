using Assignment_2_SQL;
using DeserializeExtra;
using System.Text.Json;
using WeatherData.Data;

namespace WeatherData.ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var importer = new CsvDataImporter();
            importer.ImportFromCsvFile("weather_data.csv");
            //var importer = new JsonDataImporter();
            //List<WeatherDataPoint> weatherDataPoints = importer.ImportFromJsonFile("weather_data.json");
            //importer.ImportFromJsonFile("weather_data.json");
            Console.WriteLine("placeholder");

        }
    }
}


