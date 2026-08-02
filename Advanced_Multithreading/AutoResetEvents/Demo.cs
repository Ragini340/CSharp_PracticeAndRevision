using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Advanced_Multithreading.AutoResetEvents
{
    public class Demo
    {
        private readonly AutoResetEvent autoEvent = new AutoResetEvent(false);

        public void Execute()
        {
            Thread thread = new Thread(Worker);

            thread.Start();

            Console.WriteLine("Press Enter");

            Console.ReadLine();

            autoEvent.Set();

            thread.Join();
        }

        private void Worker()
        {
            autoEvent.WaitOne();

            Console.WriteLine("Worker Started");
        }
    }
}