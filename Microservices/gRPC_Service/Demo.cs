using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Microservices.gRPC_Service
{
    class Demo
    {
        public void Execute()
        {
            GrpcService service = new GrpcService();

            service.Call();
        }
    }
}