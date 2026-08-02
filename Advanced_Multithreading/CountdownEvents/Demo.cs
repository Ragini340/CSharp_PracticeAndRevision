using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Advanced_Multithreading.CountdownEvents
{
    public class Demo
    {
        private readonly CountdownEvent countdown = new CountdownEvent(3);

        public void Execute()
        {
            for (int i = 1; i <= 3; i++)
            {
                int workerId = i;

                new Thread(() => Worker(workerId)).Start();
            }

            countdown.Wait();

            Console.WriteLine("All Workers Completed");
        }

        private void Worker(int id)
        {
            Console.WriteLine($"Worker {id} Started");

            Thread.Sleep(2000);

            Console.WriteLine($"Worker {id} Finished");

            countdown.Signal();
        }
    }
}