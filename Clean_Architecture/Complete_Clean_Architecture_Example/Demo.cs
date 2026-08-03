using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Clean_Architecture.Complete_Clean_Architecture_Example
{
    class Demo
    {
        public void Execute()
        {
            IRepository repository = new Repository();

            EmployeeService service = new EmployeeService(repository);

            service.Display();
        }
    }
}