using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Advanced_Multithreading.Mutex_POC
{
    public class Demo
    {
        private readonly Mutex mutex = new Mutex();

        public void Execute()
        {
            Thread thread1 = new Thread(Print);
            Thread thread2 = new Thread(Print);

            thread1.Start();
            thread2.Start();

            thread1.Join();
            thread2.Join();
        }

        public void Print()
        {
            mutex.WaitOne();

            Console.WriteLine($"Thread {Thread.CurrentThread.ManagedThreadId}");

            Thread.Sleep(1000);

            mutex.ReleaseMutex();
        }
    }
}