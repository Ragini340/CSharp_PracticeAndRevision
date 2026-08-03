using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Microservices.RabbitMQ_Producer
{
    class Demo
    {
        public void Execute()
        {
            Producer producer = new Producer();

            producer.Publish();
        }
    }
}