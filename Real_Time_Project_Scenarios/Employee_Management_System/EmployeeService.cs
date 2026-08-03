using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Real_Time_Project_Scenarios.Employee_Management_System
{
    class EmployeeService
    {
        private readonly List<Employee> employees = new List<Employee>();

        public void AddEmployee()
        {
            employees.Add(new Employee
            {
                Id = 1,
                Name = "Ragini",
                Salary = 125000
            });

            Console.WriteLine("Employee Added Successfully");
        }

        public void DisplayEmployees()
        {
            foreach (Employee employee in employees)
            {
                Console.WriteLine($"{employee.Id} {employee.Name} {employee.Salary}");
            }
        }
    }
}