using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Clean_Architecture.Domain_Layer
{
    public class Demo
    {
        public void Execute()
        {
            Employee employee = new Employee
            {
                Id = 1,
                Name = "Ragini",
                Salary = 1250000
            };

            Console.WriteLine(employee.Name);
        }
    }
}