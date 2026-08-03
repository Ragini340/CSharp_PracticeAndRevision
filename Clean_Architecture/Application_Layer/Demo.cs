using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Clean_Architecture.Application_Layer
{
    public class Demo
    {
        public void Execute()
        {
            IRepository repository = new EmployeeRepository();

            EmployeeService service = new EmployeeService(repository);

            service.DisplayEmployees();
        }
    }
}