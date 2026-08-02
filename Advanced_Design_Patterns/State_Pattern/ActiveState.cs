using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Advanced_Design_Patterns.State_Pattern
{
    class ActiveState : IState
    {
        public void Handle()
        {
            Console.WriteLine("Account Active");
        }
    }
}