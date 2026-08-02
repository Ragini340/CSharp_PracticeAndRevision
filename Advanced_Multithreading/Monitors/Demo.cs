using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Advanced_Multithreading.Monitors
{
    public class Demo
    {
        public void Execute()
        {
            Counter counter = new Counter();

            Thread thread = new Thread(counter.Print);

            thread.Start();
            thread.Join();
        }
    }
}