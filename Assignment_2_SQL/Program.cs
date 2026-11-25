using Assignment_2_SQL;
using DeserializeExtra;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Spectre.Console;
using System.Drawing;
using System.Text.Json;
using WeatherData.Core;
using WeatherData.Data;
using var _db = new WeatherDataPointDbContext();

// IMPORT FROM CSV
CsvDataImporter importer = new CsvDataImporter(_db);
importer.ImportFromCsvFile("weather_data.csv");

// CLEAR OUT DB
//int affected = await _db.WeatherDataPoints.Where(u => u.Id != null).ExecuteDeleteAsync();
//Console.WriteLine($"Number of rows deleted: {affected}");


//string menuChoice = Menu.MenuDisplay();

Console.WriteLine("placeholder");




