using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Advanced_Multithreading.SemaphoreSlims
{
    public class Demo
    {
        private readonly SemaphoreSlim semaphore = new SemaphoreSlim(2);

        public void Execute()
        {
            for (int i = 1; i <= 5; i++)
            {
                new Thread(Work).Start(i);
            }
        }

        private void Work(object id)
        {
            semaphore.Wait();

            Console.WriteLine($"Processing {id}");

            Thread.Sleep(2000);

            semaphore.Release();
        }
    }
}