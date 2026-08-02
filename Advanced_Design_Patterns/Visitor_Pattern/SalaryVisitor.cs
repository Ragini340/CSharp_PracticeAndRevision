using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Advanced_Design_Patterns.Visitor_Pattern
{
    class SalaryVisitor : IVisitor
    {
        public void Visit(Employee employee)
        {
            Console.WriteLine($"Salary Processed for {employee.Name}");
        }
    }
}