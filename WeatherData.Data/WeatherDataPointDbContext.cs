using Assignment_2_SQL; // TODO: Why did it work adding this to using to get the error at DbSet<WeatherDataPoint> to go away?
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace WeatherData.Data
{
    public class WeatherDataPointDbContext : DbContext
    {
        public DbSet<WeatherDataPoint> WeatherDataPoints { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=FailSafeWeatherData;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30");
        }
    }
}
