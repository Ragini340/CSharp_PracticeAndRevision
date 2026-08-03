using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Clean_Architecture.Application_Layer
{
    public class EmployeeService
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
                Console.WriteLine(employee.Name);
            }
        }
    }
}