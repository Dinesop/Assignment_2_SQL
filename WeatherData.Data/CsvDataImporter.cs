using Assignment_2_SQL;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WeatherData.Data
{
    public class CsvDataImporter(WeatherDataPointDbContext _db)
    {
        public async Task ImportFromCsvFileAsync(string filePath)
        {
            // Read the file
            string[] lines = Array.Empty<string>();
            try
            {
                lines = File.ReadAllLines(filePath);
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine($"File not found: {ex.Message}");
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine($"Permission denied reading file: {ex.Message}");
            }
            catch (IOException ex)
            {
                // Catches locked files or general I/O errors
                Console.WriteLine($"Error reading file: {ex.Message}");
            }

            // Grab existing readings
            var existingReading = new HashSet<(string?, DateTime)>();
            try
            {
                existingReading = _db.WeatherDataPoints
                       .AsEnumerable()
                       .Select(w => (w.StationName.ToUpper(), w.Timestamp))
                       .ToHashSet();
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Database query error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to load existing weather readings: {ex.Message}");
                throw;
            }
            

            var seenInFile = new HashSet<(string, DateTime)>();
            var weatherDataPoints = new List<WeatherDataPoint>();
            var errors = new List<string>();
            var errorsRawLines = new List<string>();

            //Börja på index 1 för att hoppa över rubrik raden
            for (int i = 1; i < lines.Length; i++)
            {
                int rowNumber = i + 1;
                var parts = lines[i].Split('\t');
                if (parts.Length < 4)
                {
                    errors.Add($"Rad {rowNumber}: För få kolumner");
                    errorsRawLines.Add(lines[i]);
                    continue;
                }

                string stationName = parts[0].Trim().ToUpper().Replace('_', ' ');
                string rawTimeStamp = parts[1].Trim();
                string rawTemperature = parts[2].Trim();
                string rawHumidity = parts[3].Trim();

                // Validera StationsNamn
                if (string.IsNullOrWhiteSpace(stationName))
                {
                    errors.Add($"Rad {rowNumber}: Ogiltligt Stationsnamn: {stationName}");
                    errorsRawLines.Add(lines[i]);
                    continue;
                }

                // Validera Timestamp
                if (!DateTime.TryParse(rawTimeStamp, out DateTime timeStamp))
                {
                    errors.Add($"Rad {rowNumber}: Ogiltlig tidsstämpel: {rawTimeStamp}");
                    errorsRawLines.Add(lines[i]);
                    continue;
                }

                // Validera dubbletter - EXECUTE ASYNC relevant?
                if (existingReading.Contains((stationName.ToUpper(), timeStamp)))
                {
                    errors.Add($"Rad {rowNumber}: Läsningen från station {stationName} vid tidpunkt {rawTimeStamp} finns redan.");
                    errorsRawLines.Add(lines[i]);
                    continue;
                }

                var key = (stationName, timeStamp);
                if (!seenInFile.Add(key))
                {
                    errors.Add($"Rad {rowNumber}: Läsningen från station {stationName} vid tidpunkt {rawTimeStamp} finns redan.");
                    errorsRawLines.Add(lines[i]);
                    continue;
                }

                // Validera Temperature
                if (!double.TryParse(rawTemperature.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out double temperature))
                {
                    errors.Add($"Rad {rowNumber}: Ogiltlig temperatur: {rawTemperature}");
                    errorsRawLines.Add(lines[i]);
                    continue;
                }
                if (temperature < -100 || temperature > 100)
                {
                    errors.Add($"Rad {rowNumber}: Tmperatur utanför gränsvärden: {temperature}");
                    errorsRawLines.Add(lines[i]);
                    continue;
                }

                // Validera Humiditet
                if (!double.TryParse(rawHumidity.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out double humidity))
                {
                    errors.Add($"Rad {rowNumber}: Ogiltlig humiditet: {rawHumidity}");
                    errorsRawLines.Add(lines[i]);
                    continue;
                }
                if (humidity < 0 || humidity > 100)
                {
                    errors.Add($"Rad {rowNumber}: Humiditet utanför gränsvärden: {humidity}");
                    errorsRawLines.Add(lines[i]);
                    continue;
                }
               
                // Kommer vi hit så är raden juste
                weatherDataPoints.Add(new WeatherDataPoint
                {
                    StationName = stationName,
                    Timestamp = timeStamp,
                    Temperature = temperature,
                    Humidity = humidity,
                    DataSource = ".csv"
                });
            }

            _db.WeatherDataPoints.AddRange(weatherDataPoints);
            await _db.SaveChangesAsync();

            Console.WriteLine();
            Console.WriteLine($"Import klar! Godkända: {weatherDataPoints.Count} | Avvisade: {errors.Count}");
            foreach (var item in errors)
            {
                Console.WriteLine(item);
            }
            // Write to log file. 
            FileHandling.WriteListToTxtFile("bad_data.log", errorsRawLines);

    }
    }
}
