using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Advanced_Multithreading.Semaphores
{
    public class Demo
    {
        private readonly Semaphore semaphore = new Semaphore(2, 2);

        public void Execute()
        {
            for (int i = 1; i <= 5; i++)
            {
                new Thread(Work).Start(i);
            }
        }

        public void Work(object id)
        {
            semaphore.WaitOne();

            Console.WriteLine($"Thread {id} Entered");

            Thread.Sleep(2000);

            Console.WriteLine($"Thread {id} Leaving");

            semaphore.Release();
        }
    }
}