using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Assignment_2_SQL
{
    public class WeatherDataPoint
    {
        public int Id { get; set; }
        [Required, MaxLength(100)]
        public string StationName { get; set; } 
        public DateTime Timestamp { get; set; } 
        public double Temperature { get; set; } 
        public double Humidity { get; set; }
        [Required, MaxLength(50)]
        public string DataSource { get; set; }

        public WeatherDataPoint()
        {
            
        }
    }
    
    
}
