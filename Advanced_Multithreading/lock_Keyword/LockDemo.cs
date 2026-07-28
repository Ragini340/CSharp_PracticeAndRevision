using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Advanced_Multithreading.lock_Keyword
{
    public class LockDemo
    {
        public void Execute()
        {
            Counter counter = new Counter();

            Thread thread1 = new Thread(counter.Increment);
            Thread thread2 = new Thread(counter.Increment);

            thread1.Start();
            thread2.Start();

            thread1.Join();
            thread2.Join();
        }
    }
}