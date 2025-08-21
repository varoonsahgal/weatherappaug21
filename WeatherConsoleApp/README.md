# Weather Console Application

This is a simple console application that retrieves and displays the current weather for a specified city using an external weather API.

## Project Structure

```
WeatherConsoleApp
├── src
│   └── WeatherConsoleApp
│       ├── Program.cs
│       ├── WeatherService.cs
│       ├── Models
│       │   └── WeatherInfo.cs
│       ├── appsettings.json
│       └── WeatherConsoleApp.csproj
├── .gitignore
└── README.md
```

## Getting Started

### Prerequisites

- .NET SDK (version 5.0 or later)
- An API key from a weather service provider (e.g., OpenWeatherMap, WeatherAPI)

### Installation

1. Clone the repository:
   ```
   git clone <repository-url>
   ```

2. Navigate to the project directory:
   ```
   cd WeatherConsoleApp/src/WeatherConsoleApp
   ```

3. Install the required dependencies:
   ```
   dotnet restore
   ```

### Configuration

1. Open `appsettings.json` and add your API key and base URL for the weather service:
   ```json
   {
       "WeatherService": {
           "ApiKey": "YOUR_API_KEY",
           "BaseUrl": "https://api.openweathermap.org/data/2.5/weather"
       }
   }
   ```

### Running the Application

To run the application, use the following command:
```
dotnet run
```

You will be prompted to enter a city name. The application will then fetch and display the current weather information for that city.

### Example

```
Enter city name: London
Current weather in London:
Temperature: 15°C
Condition: Clear
```

## Contributing

Feel free to submit issues or pull requests for improvements or bug fixes.

## License

This project is licensed under the MIT License.