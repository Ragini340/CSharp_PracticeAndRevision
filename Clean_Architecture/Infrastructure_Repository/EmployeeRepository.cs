using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Clean_Architecture.Infrastructure_Repository
{
    public class EmployeeRepository : IEmployeeRepository
    {
        public List<Employee> GetAll()
        {
            return new List<Employee>
            {
                new Employee { Id = 1, Name = "Ragini" },
                new Employee { Id = 2, Name = "Ragini Singh" }
            };
        }
    }
}