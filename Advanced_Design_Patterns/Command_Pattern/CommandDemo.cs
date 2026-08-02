using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Advanced_Design_Patterns.Command_Pattern
{
    class CommandDemo
    {
        public void Execute()
        {
            Light light = new Light();

            ICommand command = new LightCommand(light);

            command.Execute();
        }
    }
}