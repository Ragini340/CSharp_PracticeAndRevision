using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Real_Time_Project_Scenarios.Complete_Enterprise_Application
{
    class Repository : IRepository
    {
        public List<Employee> GetEmployees()
        {
            return new List<Employee>
            {
                new Employee{ Id=1, Name="Ragini"},
                new Employee{ Id=2, Name="Raginu Singh"}
            };
        }
    }
}