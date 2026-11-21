using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_2_SQL
{
    public class WeatherDataPoint
    {
        public int Id { get; set; }
        public string StationName { get; set; } = null!; // will declare the value as NOT NULL in the database
        public DateTime Timestamp { get; set; } // TODO should be an DateTime ?
        public double Temperature { get; set; } // TODO should be an int ?
        public double Humidity { get; set; } // TODO should be an double ?
        public string DataSource { get; set; } = "Imported"; // TODO: Should this be a list?

        public WeatherDataPoint()
        {
            
        }
    }
    
    
}
