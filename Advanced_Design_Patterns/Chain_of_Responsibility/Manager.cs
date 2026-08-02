using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Advanced_Design_Patterns.Chain_of_Responsibility
{
    class Manager : Approver
    {
        public override void Approve(int amount)
        {
            if (amount <= 10000)
            {
                Console.WriteLine("Manager Approved");
            }
            else
            {
                next.Approve(amount);
            }
        }
    }
}