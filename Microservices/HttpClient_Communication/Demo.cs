using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Microservices.HttpClient_Communication
{
    class Demo
    {
        public async Task Execute()
        {
            WeatherService service = new WeatherService();

            await service.GetWeather();
        }
    }
}