using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Clean_Architecture.Complete_Clean_Architecture_Example
{
    class EmployeeService
    {
        private readonly IRepository repository;

        public EmployeeService(IRepository repository)
        {
            this.repository = repository;
        }

        public void Display()
        {
            foreach (Employee employee in repository.GetEmployees())
            {
                Console.WriteLine($"{employee.Id} {employee.Name}");
            }
        }
    }
}