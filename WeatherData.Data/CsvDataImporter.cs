using Assignment_2_SQL;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace WeatherData.Data
{
    public class CsvDataImporter (WeatherDataPointDbContext _db)
    {
        public void ImportFromCsvFile(string filePath)
        {
            var lines = File.ReadAllLines(filePath);

            var existingReading = _db.WeatherDataPoints
                .AsEnumerable()
                .Select(w => (w.StationName.ToUpper(), w.Timestamp))
                .ToHashSet();

            var seenInFile = new HashSet<string>();
            var weatherDataPoints = new List<WeatherDataPoint>();
            var errors = new List<string>();

            ////Börja på index 1 för att hoppa över rubrik raden
            for (int i = 1; i < lines.Length; i++)
            {
                int rowNumber = i + 1;
                var parts = lines[i].Split('\t'); // Splittar på backslash t = tab tecken
                if (parts.Length < 4)
                {
                    errors.Add($"Rad {rowNumber}: För få kolumner");
                    continue;
                }

                string stationName = parts[0].Trim().ToUpper();
                string rawTimeStamp = parts[1].Trim();
                string rawTemperature = parts[2].Trim();
                string rawHumidity = parts[3].Trim();

                // Validera StationsNamn
                if (string.IsNullOrWhiteSpace(stationName))
                {
                    errors.Add($"Rad {rowNumber}: Ogiltligt Stationsnamn: {stationName}");
                    continue;
                }

                // Validera Timestamp
                if (!DateTime.TryParse(rawTimeStamp, out DateTime timeStamp))
                {
                    errors.Add($"Rad {rowNumber}: Ogiltlig tidsstämpel: {rawTimeStamp}");
                    continue;
                }

                // TODO Validera dubbletter - EXECUTE ASYNC relevant?
                if (existingReading.Contains((stationName.ToUpper(), timeStamp)))
                {
                    errors.Add($"Rad {rowNumber}: Läsningen från station {stationName} vid tidpunkt {rawTimeStamp} finns redan.");
                    continue;
                }

                // Validera Temperature
                if (!double.TryParse(rawTemperature, NumberStyles.Number, CultureInfo.InvariantCulture, out double temperature))
                {
                    errors.Add($"Rad {rowNumber}: Ogiltlig temperatur: {rawTemperature}");
                    continue;
                }
                
                // Validera Humiditet
                if (!double.TryParse(rawHumidity, NumberStyles.Number, CultureInfo.InvariantCulture, out double humidity))
                {
                    errors.Add($"Rad {rowNumber}: Ogiltlig humiditet: {rawHumidity}");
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
            _db.SaveChanges();

            Console.WriteLine();
            Console.WriteLine($"Import klar! Godkända: {weatherDataPoints.Count} | Avvisade: {errors.Count}");
            foreach (var item in errors)
            {
                Console.WriteLine(item);
            }
            // Write to log file. 
            FileHandling.WriteListToTxtFile("bad_data.log", errors);

        }
    }
}
