using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Microservices.RabbitMQ_Consumer
{
    class Demo
    {
        public void Execute()
        {
            Consumer consumer = new Consumer();

            consumer.Consume();
        }
    }
}