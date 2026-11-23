using System;
using System.Collections.Generic;
using System.Text;

namespace WeatherData.Data
{
    public class FileHandling
    {
        public static string Read(string filePath)
        {
            return System.IO.File.ReadAllText(filePath);
        }

        public static bool Save(string filePath, string content)
        {
            System.IO.File.WriteAllText(filePath, content);
            return true;
        }
        public static bool CheckForFile(string filePath)
        {
            if (System.IO.File.Exists(filePath)) return true;
            else return false;

        }
        public static bool CreateFile(string filePath)
        {
            System.IO.File.Create(filePath); return true;
        }
        public static bool WriteListToTxtFile(string filePath, List<string> list)
        {

            StreamWriter reader = new StreamWriter(filePath);
            using (reader)
            {
                foreach (var entry in list)
                    reader.WriteLine(entry);
            }

            return true;
        }
    }
}
