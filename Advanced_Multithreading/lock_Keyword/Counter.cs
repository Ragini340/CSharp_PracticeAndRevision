using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Advanced_Multithreading.lock_Keyword
{
    public class Counter
    {
        private int count = 0;
        private readonly object locker = new object();

        public void Increment()
        {
            lock (locker)
            {
                count++;

                Console.WriteLine($"{Thread.CurrentThread.ManagedThreadId} : {count}");
            }
        }
    }
}