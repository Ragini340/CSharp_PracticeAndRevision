using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Microservices.HttpClient_Communication
{
    class Driver
    {
        public static async Task Main(string[] args)
        {
            Demo demo = new Demo();

            await demo.Execute();
        }
    }
}