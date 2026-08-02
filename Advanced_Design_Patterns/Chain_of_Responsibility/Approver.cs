using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Advanced_Design_Patterns.Chain_of_Responsibility
{
    abstract class Approver
    {
        protected Approver next;

        public void SetNext(Approver approver)
        {
            next = approver;
        }

        public abstract void Approve(int amount);
    }
}