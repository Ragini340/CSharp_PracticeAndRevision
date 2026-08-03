using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Microservices.Dockerized_Microservice
{
    class Demo
    {
        public void Execute()
        {
            DockerService service = new DockerService();

            service.Display();
        }
    }
}