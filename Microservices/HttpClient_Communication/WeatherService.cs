using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Microservices.HttpClient_Communication
{
    class WeatherService
    {
        private readonly HttpClient client = new HttpClient();

        public async Task GetWeather()
        {
            string response = await client.GetStringAsync("https://localhost:5049/api/weather");

            Console.WriteLine(response);
        }
    }
}