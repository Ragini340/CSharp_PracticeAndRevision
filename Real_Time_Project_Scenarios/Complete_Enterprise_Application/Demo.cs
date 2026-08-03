using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Real_Time_Project_Scenarios.Complete_Enterprise_Application
{
    class Demo
    {
        public void Execute()
        {
            IRepository repository = new Repository();

            EmployeeService service = new EmployeeService(repository);

            service.DisplayEmployees();
        }
    }
}