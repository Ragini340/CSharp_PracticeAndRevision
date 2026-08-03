using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Clean_Architecture.Application_Layer
{
    public class EmployeeRepository : IRepository
    {
        public List<Employee> GetEmployees()
        {
            return new List<Employee>
            {
                new Employee{ Name="Ragini"},
                new Employee{ Name="Ragini Singh"}
            };
        }
    }
}