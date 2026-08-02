using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Advanced_Design_Patterns.Facade_Pattern
{
    class ComputerFacade
    {
        private readonly CPU cpu = new CPU();
        private readonly Memory memory = new Memory();

        public void StartComputer()
        {
            cpu.Start();
            memory.Load();
        }
    }
}