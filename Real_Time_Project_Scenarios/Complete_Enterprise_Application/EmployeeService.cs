using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Real_Time_Project_Scenarios.Complete_Enterprise_Application
{
    class EmployeeService
    {
        private readonly IRepository repository;

        public EmployeeService(IRepository repository)
        {
            this.repository = repository;
        }

        public void DisplayEmployees()
        {
            foreach (Employee employee in repository.GetEmployees())
            {
                Console.WriteLine($"{employee.Id} {employee.Name}");
            }
        }
    }
}