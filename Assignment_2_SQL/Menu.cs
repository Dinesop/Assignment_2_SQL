using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Text;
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

        public static void MenuChoice(WeatherDataPointDbContext _db)
        {
            bool powerSwitch = true;
            while (powerSwitch)
            {
                string menuChoice = MenuDisplay();
                switch (menuChoice)
                {
                    case "Import Historical Data":
                        // IMPORT FROM CSV
                        CsvDataImporter importer = new CsvDataImporter(_db);
                        importer.ImportFromCsvFile("weather_data.csv");
                        break;

                    case "Live Weather API":
                        break;

                    case "Weather Statistics":
                        break;

                    case "Exit":
                        powerSwitch = false;
                        break;
                }
            }
            
                
        }
        
    }
}
