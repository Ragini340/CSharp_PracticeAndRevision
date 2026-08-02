using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Advanced_Design_Patterns.Visitor_Pattern
{
    class Demo
    {
        public void Execute()
        {
            Employee employee = new Employee
            {
                Name = "Ragini"
            };

            employee.Accept(new SalaryVisitor());
        }
    }
}