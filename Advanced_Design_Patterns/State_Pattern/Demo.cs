using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Advanced_Design_Patterns.State_Pattern
{
    class Demo
    {
        public void Execute()
        {
            Account account = new Account();

            account.State = new ActiveState();

            account.Display();
        }
    }
}