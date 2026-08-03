using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Real_Time_Project_Scenarios.Logging_Framework
{
    class Driver
    {
        public static void Main(string[] args)
        {
            EmployeeService service = new EmployeeService(new ConsoleLogger());

            service.Save();
        }
    }
}