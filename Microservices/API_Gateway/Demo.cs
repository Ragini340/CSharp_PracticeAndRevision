using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Microservices.API_Gateway
{
    class Demo
    {
        public void Execute()
        {
            ApiGateway gateway = new ApiGateway();

            gateway.Route();
        }
    }
}