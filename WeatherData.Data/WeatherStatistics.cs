using Assignment_2_SQL;
using Microsoft.EntityFrameworkCore;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Text;
using WeatherData.Data;

namespace WeatherData.Core
{
    public class WeatherStatistics
    {

        public static async Task StationStatistics(WeatherDataPointDbContext _db)
        {
            //Pick station to display
            List<string> listAllStations = await _db.WeatherDataPoints
                .Select(s => s.StationName)
                .Distinct()
                .ToListAsync();

            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                .Title("Select an [green]environment[/]:")
                .AddChoices(listAllStations));

            var stationValues = await _db.WeatherDataPoints
                .Where(s => s.StationName == choice)
                .OrderBy(s => s.Timestamp)
                .Select(s => new { s.Id, s.StationName, s.Timestamp, s.Temperature, s.Humidity })
                .ToListAsync();

            if (stationValues.Count == 0)
            {
                AnsiConsole.WriteLine($"[yellow] {choice} saknar mätdata. [/]");
            }

            var table = new Spectre.Console.Table()
                .RoundedBorder()
                .BorderColor(Spectre.Console.Color.Aqua)
                .Title($"Station: {stationValues[0].StationName}");

            // Setup table columns

            table.AddColumn("Timestamp");
            table.AddColumn("Temperature");
            table.AddColumn("Humidity");

            // Row setup
            foreach (var s in stationValues)
            {
                table.AddRow(
                    s.Timestamp.ToString("yyyy-MM-dd HH:mm"),
                    $"{s.Temperature} °C",
                    $"{s.Humidity} %");
            }

            AnsiConsole.Write(table);

        }
    }
}
