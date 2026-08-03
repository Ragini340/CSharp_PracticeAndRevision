using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Clean_Architecture.Complete_Clean_Architecture_Example
{
    class Repository : IRepository
    {
        public List<Employee> GetEmployees()
        {
            return new List<Employee>
            {
                new Employee{ Id = 1, Name = "Ragini" },
                new Employee{ Id = 2, Name = "Ragini Singh" }
            };
        }
    }
}