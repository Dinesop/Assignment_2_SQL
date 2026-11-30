using Assignment_2_SQL;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Configuration;
using Spectre.Console;
using System.Drawing;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using WeatherData.ConsoleApp;
using WeatherData.Data;
using static System.Net.WebRequestMethods;
using static System.Runtime.InteropServices.JavaScript.JSType;

var config = new ConfigurationBuilder()
.AddJsonFile("appsettings.json", optional: false)
.AddUserSecrets<Program>(optional: true)
.Build();

var options = new DbContextOptionsBuilder<WeatherDataPointDbContext>()
.UseSqlServer(config.GetConnectionString("DefaultConnection")).Options;


using var _db = new WeatherDataPointDbContext(options);

//var readingCheck = _db.WeatherDataPoints
//    .First();

//Console.WriteLine($"Verifierat: {readingCheck.StationName} har temperatur {readingCheck.Temperature} °C vid tidpunkt {readingCheck.Timestamp}");

//await CheckWeather(_db);

await Menu.MenuChoiceAsync(_db);
//Menu.MenuChoice(_db);







