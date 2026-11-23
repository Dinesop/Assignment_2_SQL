using Assignment_2_SQL;
using DeserializeExtra;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Spectre.Console;
using System.Drawing;
using System.Text.Json;
using WeatherData.Core;
using WeatherData.Data;
using var _db = new WeatherDataPointDbContext();


CsvDataImporter importer = new CsvDataImporter(_db);
importer.ImportFromCsvFile("weather_data.csv");

//string menuChoice = Menu.MenuDisplay();

Console.WriteLine("placeholder");


//namespace WeatherData.ConsoleApp
//{

//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            CsvDataImporter importer = new CsvDataImporter(_db);
//            importer.ImportFromCsvFile("weather_data.csv");

//            //string menuChoice = Menu.MenuDisplay();

//            Console.WriteLine("placeholder");

//        }


//    }
//}


