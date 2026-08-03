using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Clean_Architecture.Complete_Clean_Architecture_Example
{
    public class Driver
    {
        public static void Main(string[] args)
        {
            Demo demo = new Demo();

            demo.Execute();
        }
    }
}