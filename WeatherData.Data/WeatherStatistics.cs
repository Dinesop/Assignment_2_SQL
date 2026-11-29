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

            var minTemp = stationValues.Min(s => s.Temperature);
            var maxTemp = stationValues.Max(s => s.Temperature);
            var avgTemp = stationValues.Average(s => s.Temperature);

            var summaryTable = new Spectre.Console.Table()
                .RoundedBorder()
                .BorderColor(Spectre.Console.Color.Blue)
                .Title($"[bold]Summary for station: {stationValues[0].StationName}[/]");

            //summaryTable.Border(TableBorder.Rounded);
            summaryTable.Border(TableBorder.DoubleEdge);
            summaryTable.Border(TableBorder.Horizontal);


            // Setup table columns
            summaryTable.AddColumn(" ");
            //summaryTable.AddColumn("Timestamp");
            summaryTable.AddColumn("Temperature");


            // Row setup
            // TODO add timestamp for when the min and max and timespan for avg
            summaryTable.AddRow("[red]Highest[/] temperature :", $"{maxTemp:N2} °C");
            summaryTable.AddRow("[Aqua]Lowest[/] temperature:", $"{minTemp:N2} °C");
            summaryTable.AddRow("[green]Average[/] temperature :", $"{avgTemp:N2} °C");

            var table = new Spectre.Console.Table()
                .RoundedBorder()
                .BorderColor(Spectre.Console.Color.Blue)
                .Title($"[bold]Station: {stationValues[0].StationName}[/]");

            table.Border(TableBorder.Rounded);
            table.Border(TableBorder.DoubleEdge);

            // Setup table columns
            table.AddColumn("Timestamp");
            table.AddColumn("Temperature");
            table.AddColumn("Humidity");

            // Row setup
            foreach (var s in stationValues)
            {
                table.AddRow(
                    s.Timestamp.ToString("yyyy-MM-dd HH:mm"),
                    $"{s.Temperature:N2} °C",
                    $"{s.Humidity:N2} %");
            }

            AnsiConsole.Write(new Columns(table, summaryTable));

        }
    }
}
