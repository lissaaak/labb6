using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace WeatherLab
{
    public struct Weather
    {
        public string Country { get; set; }
        public string Name { get; set; }
        public double Temp { get; set; }
        public string Description { get; set; }

        public override string ToString()
        {
            return $"[{Country}] {Name}: {Temp}°C, {Description}";
        }
    }

    public class OpenWeatherResponse
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("sys")]
        public SysInfo Sys { get; set; }

        [JsonPropertyName("main")]
        public MainInfo Main { get; set; }

        [JsonPropertyName("weather")]
        public WeatherInfo[] Weather { get; set; }
    }

    public class SysInfo { [JsonPropertyName("country")] public string Country { get; set; } }
    public class MainInfo { [JsonPropertyName("temp")] public double Temp { get; set; } }
    public class WeatherInfo { [JsonPropertyName("description")] public string Description { get; set; } }

    class Program
    {
        const string ApiKey = "a462a60e2c09d63c16d233193400d5a8";
        const string BaseUrl = "https://api.openweathermap.org/data/2.5/weather";

        static async Task Main(string[] args)
        {
            List<Weather> weatherCollection = new List<Weather>();
            Random rnd = new Random();
            using HttpClient client = new HttpClient();

            while (weatherCollection.Count < 50)
            {
                double lat = rnd.NextDouble() * 180 - 90;
                double lon = rnd.NextDouble() * 360 - 180;

                string url = $"{BaseUrl}?lat={lat}&lon={lon}&appid={ApiKey}&units=metric";

                try
                {
                    var response = await client.GetAsync(url);
                    if (response.IsSuccessStatusCode)
                    {
                        var jsonString = await response.Content.ReadAsStringAsync();
                        var data = JsonSerializer.Deserialize<OpenWeatherResponse>(jsonString);

                        if (data != null && !string.IsNullOrEmpty(data.Name) && data.Sys != null && !string.IsNullOrEmpty(data.Sys.Country))
                        {
                            var w = new Weather
                            {
                                Country = data.Sys.Country,
                                Name = data.Name,
                                Temp = data.Main.Temp,
                                Description = data.Weather.Length > 0 ? data.Weather[0].Description : "no description"
                            };

                            weatherCollection.Add(w);
                            Console.WriteLine($"[{weatherCollection.Count}/50] Найден город: {w.Name}, {w.Country}");
                        }
                    }
                }
                catch (Exception ex)
                {

                }
            }

 
            var maxTempCity = weatherCollection.OrderByDescending(w => w.Temp).First();
            var minTempCity = weatherCollection.OrderBy(w => w.Temp).First();

            Console.WriteLine($"1. Максимальная температура: {maxTempCity.Temp}°C в стране {maxTempCity.Country} ({maxTempCity.Name})");
            Console.WriteLine($"   Минимальная температура: {minTempCity.Temp}°C в стране {minTempCity.Country} ({minTempCity.Name})");

            var avgTemp = weatherCollection.Average(w => w.Temp);
            Console.WriteLine($"2. Средняя температура: {avgTemp:F2}°C");

            var uniqueCountriesCount = weatherCollection.Select(w => w.Country).Distinct().Count();
            Console.WriteLine($"3. Количество уникальных стран в коллекции: {uniqueCountriesCount}");

            var targetDescriptions = new[] { "clear sky", "rain", "few clouds" };

            var foundItem = weatherCollection
                .FirstOrDefault(w => targetDescriptions.Contains(w.Description));

            Console.Write("4. Первое совпадение: ");
            if (!string.IsNullOrEmpty(foundItem.Name)) 
            {
                Console.WriteLine($"{foundItem.Country}, {foundItem.Name} ({foundItem.Description})");
            }
            else
            {
                Console.WriteLine("Не найдено.");
            }

            Console.ReadKey();
        }
    }
}