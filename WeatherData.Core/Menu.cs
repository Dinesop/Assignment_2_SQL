using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Text;

namespace WeatherData.Core
{
    public class Menu
    {
        public static string MenuDisplay()
        {
            var choice = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                    .Title("Select an [green]environment[/]:")
                    .AddChoices("Import Historical Data", "Live Weather API", "Weather Statistics", "Exit"));
            return choice;
        }
        
    }
}
