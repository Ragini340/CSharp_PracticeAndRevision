using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Authentication_Authorization.Secure_Employee_API
{
    class EmployeeService
    {
        private readonly List<Employee> employees =
            new List<Employee>
            {
                new Employee { Id = 1, Name = "Ragini" },
                new Employee { Id = 2, Name = "Ragini Singh" }
            };

        public void GetEmployees(string role)
        {
            if (role != "Admin")
            {
                Console.WriteLine("Unauthorized Access");
                return;
            }

            foreach (Employee employee in employees)
            {
                Console.WriteLine($"{employee.Id} {employee.Name}");
            }
        }
    }
}