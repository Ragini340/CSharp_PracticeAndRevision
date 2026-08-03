using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Microservices.What_Is_Microservice
{
    class MicroserviceInfo
    {
        public void Display()
        {
            Console.WriteLine("Microservice is an independently deployable service.");
            Console.WriteLine("Each service has its own database.");
            Console.WriteLine("Services communicate using HTTP, gRPC or Messaging.");
        }
    }
}