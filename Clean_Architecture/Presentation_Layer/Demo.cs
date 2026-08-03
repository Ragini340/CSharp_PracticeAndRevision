using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Clean_Architecture.Presentation_Layer
{
    public class Demo
    {
        public void Execute()
        {
            EmployeeController controller = new EmployeeController();

            controller.GetEmployees();
        }
    }
}