using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Advanced_Multithreading.Barriers
{
    public class Demo
    {
        public void Execute()
        {
            Barrier barrier = new Barrier(2);

            Thread thread1 = new Thread(() =>
            {
                Console.WriteLine("Thread1 Phase1");
                barrier.SignalAndWait();
                Console.WriteLine("Thread1 Phase2");
            });

            Thread thread2 = new Thread(() =>
            {
                Console.WriteLine("Thread2 Phase1");
                barrier.SignalAndWait();
                Console.WriteLine("Thread2 Phase2");
            });

            thread1.Start();
            thread2.Start();

            thread1.Join();
            thread2.Join();
        }
    }
}