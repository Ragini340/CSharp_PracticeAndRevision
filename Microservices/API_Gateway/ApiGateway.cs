using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Microservices.API_Gateway
{
    class ApiGateway
    {
        public void Route()
        {
            Console.WriteLine("Routing Request to Employee Service");
            Console.WriteLine("Routing Request to Order Service");
            Console.WriteLine("Routing Request to Payment Service");
        }
    }
}