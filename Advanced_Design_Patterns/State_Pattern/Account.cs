using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Advanced_Design_Patterns.State_Pattern
{
    class Account
    {
        public IState State { get; set; }

        public void Display()
        {
            State.Handle();
        }
    }
}