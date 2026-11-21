using Assignment_2_SQL;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Text.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WeatherData.Data
{
    public class JsonDataImporter
    {
        public List<WeatherDataPoint> ImportFromJsonFile(string filePath)
        {
            bool fileExists = FileHandling.CheckForFile(filePath);

            var seenInFile = new HashSet<string>();
            var validDataPoints = new List<WeatherDataPoint>();

            var errors = new List<(string Path, Exception Error)>();
            List<WeatherDataPoint>? weatherDataPoints = null;

            try
            {
                var unloadedJson = FileHandling.Read(filePath);
                weatherDataPoints = JsonSerializer.Deserialize<List<WeatherDataPoint>>(unloadedJson);
            }
            catch (Exception e)
            {
                errors.Add((filePath, e));
            }

            if (weatherDataPoints is not null)
            {
                return weatherDataPoints;
            }
            else return null;

            //else { Console.WriteLine($"The file: \" {filePath} \" doesn't exsist. Check spelling and try again."); };



        }
    }
}
