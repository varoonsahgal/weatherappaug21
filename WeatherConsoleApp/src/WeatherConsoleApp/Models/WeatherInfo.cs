using System.Text.Json.Serialization;

public class WeatherInfo
{
    [JsonPropertyName("name")]
    public string City { get; set; }

    [JsonPropertyName("main")]
    public MainInfo Main { get; set; }

    [JsonPropertyName("weather")]
    public WeatherDescription[] Weather { get; set; }

    // Convenience properties
    [JsonIgnore]
    public double Temperature => Main?.Temp ?? 0;

    [JsonIgnore]
    public string Condition => Weather != null && Weather.Length > 0 ? Weather[0].Description : string.Empty;
}

public class MainInfo
{
    [JsonPropertyName("temp")]
    public double Temp { get; set; }
}

public class WeatherDescription
{
    [JsonPropertyName("description")]
    public string Description { get; set; }
}