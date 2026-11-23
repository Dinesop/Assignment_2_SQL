using Assignment_2_SQL;
using DeserializeExtra;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Spectre.Console;
using System.Drawing;
using System.Text.Json;
using WeatherData.Core;
using WeatherData.Data;

namespace WeatherData.ConsoleApp
{

    internal class Program
    {
        static void Main(string[] args)
        {
            var importer = new CsvDataImporter();
            importer.ImportFromCsvFile("weather_data.csv");

            //string menuChoice = Menu.MenuDisplay();

            Console.WriteLine("placeholder");

        }


    }
}


