using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Advanced_Design_Patterns.Chain_of_Responsibility
{
    class Director : Approver
    {
        public override void Approve(int amount)
        {
            Console.WriteLine("Director Approved");
        }
    }
}