using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Text;
using WeatherData.Core;
using WeatherData.Data;

namespace WeatherData.ConsoleApp
{
    public class Menu
    {
        public static string MenuDisplay()
        {
            var choice = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                    .Title("[blue]Select an menu option:[/]")
                    .AddChoices("Import Historical Data", "Live Weather API", "Weather Statistics", "Exit"));
            return choice;
        }

        public static async Task MenuChoiceAsync(WeatherDataPointDbContext _db)
        {
            bool powerSwitch = true;
            while (powerSwitch)
            {
                string menuChoice = MenuDisplay();
                switch (menuChoice)
                {
                    case "Import Historical Data":
                        CsvDataImporter importer = new CsvDataImporter(_db);
                        await importer.ImportFromCsvFileAsync("weather_data.csv");
                        break;

                    case "Live Weather API":
                        await WeatherService.CheckWeather(_db);
                        break;

                    case "Weather Statistics":
                        await WeatherStatistics.StationStatistics(_db);
                        break;

                    case "Exit":
                        powerSwitch = false;
                        break;
                }
            }
            
                
        }
        
    }
}
