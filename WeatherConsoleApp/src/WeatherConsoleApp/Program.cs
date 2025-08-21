using System;
using System.IO;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace WeatherConsoleApp
{
    class Program
    {
        static async Task Main(string[] args)
        {
            // Load configuration from appsettings.json
            string baseUrl = "";

            try
            {
                var json = File.ReadAllText("appsettings.json");
                var j = JObject.Parse(json);
                baseUrl = j["WeatherApi"]?["BaseUrl"]?.ToString();
            }
            catch (Exception)
            {
                // ignore and allow values to be empty
            }

            if (string.IsNullOrWhiteSpace(baseUrl))
            {
                Console.WriteLine("Please set a valid BaseUrl in appsettings.json under WeatherApi:BaseUrl before running.");
                return;
            }

            Console.WriteLine("Enter the name of the city:");
            string city = Console.ReadLine();

            var weatherService = new WeatherService(baseUrl);
            var weatherInfo = await weatherService.GetWeatherAsync(city);

            if (weatherInfo != null)
            {
                Console.WriteLine($"Weather in {weatherInfo.City}:");
                Console.WriteLine($"Temperature: {weatherInfo.Temperature}°F");
                Console.WriteLine($"Condition: {weatherInfo.Condition}");
            }
            else
            {
                Console.WriteLine("Could not retrieve weather data. Please check the city name and try again.");
            }
        }
    }
}