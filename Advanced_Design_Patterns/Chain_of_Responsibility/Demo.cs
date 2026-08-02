using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Advanced_Design_Patterns.Chain_of_Responsibility
{
    class Demo
    {
        public void Execute()
        {
            Manager manager = new Manager();
            Director director = new Director();

            manager.SetNext(director);

            manager.Approve(50000);
        }
    }
}