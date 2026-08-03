using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Microservices.RabbitMQ_Consumer
{
    class Program
    {
        public static void Main(string[] args)
        {
            Demo demo = new Demo();

            demo.Execute();
        }
    }
}