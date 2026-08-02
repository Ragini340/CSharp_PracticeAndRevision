using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Advanced_Design_Patterns.Facade_Pattern
{
    class Demo
    {
        public void Execute()
        {
            ComputerFacade computer = new ComputerFacade();

            computer.StartComputer();
        }
    }
}