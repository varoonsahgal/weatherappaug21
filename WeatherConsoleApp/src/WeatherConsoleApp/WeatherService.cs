using System;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace WeatherConsoleApp
{
    public class WeatherService
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;

        // Removed apiKey parameter since wttr.in does not require a key
        public WeatherService(string baseUrl)
        {
            _httpClient = new HttpClient();
            _baseUrl = baseUrl?.TrimEnd('/');
        }

        public async Task<WeatherInfo> GetWeatherAsync(string city)
        {
            if (string.IsNullOrWhiteSpace(city))
                return null;

            try
            {
                // wttr.in returns JSON for format=j1
                var url = $"{_baseUrl}/{Uri.EscapeDataString(city)}?format=j1";
                var json = await _httpClient.GetStringAsync(url);

                var j = JObject.Parse(json);
                var current = j["current_condition"]?[0];
                if (current == null)
                    return null;

                // Use Fahrenheit value instead of Celsius
                var tempF = current["temp_F"]?.ToString();
                var desc = current["weatherDesc"]?[0]?["value"]?.ToString();

                return new WeatherInfo
                {
                    City = city,
                    Temperature = tempF,
                    Condition = desc
                };
            }
            catch (Exception)
            {
                // Return null on failure
                return null;
            }
        }
    }

    // New simple model kept in same file to avoid adding files
    public class WeatherInfo
    {
        public string City { get; set; }
        public string Temperature { get; set; } // temperature in °F as string from API
        public string Condition { get; set; }
    }
}