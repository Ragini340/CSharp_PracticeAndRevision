using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

namespace PracticeAndRevision.Advanced_Multithreading.Monitors
{
    public class Counter
    {
        private readonly object locker = new object();

        public void Print()
        {
            Monitor.Enter(locker);

            try
            {
                Console.WriteLine("Inside Monitor");
            }
            finally
            {
                Monitor.Exit(locker);
            }
        }
    }
}