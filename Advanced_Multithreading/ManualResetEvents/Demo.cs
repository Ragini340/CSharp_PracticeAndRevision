using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Advanced_Multithreading.ManualResetEvents
{
    public class Demo
    {
        private readonly ManualResetEvent manualEvent = new ManualResetEvent(false);

        public void Execute()
        {
            Thread thread1 = new Thread(Worker);
            Thread thread2 = new Thread(Worker);

            thread1.Start();
            thread2.Start();

            Console.WriteLine("Press Enter");

            Console.ReadLine();

            manualEvent.Set();

            thread1.Join();
            thread2.Join();
        }

        private void Worker()
        {
            manualEvent.WaitOne();

            Console.WriteLine($"Running {Thread.CurrentThread.ManagedThreadId}");
        }
    }
}