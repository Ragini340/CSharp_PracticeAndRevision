using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Real_Time_Project_Scenarios.Employee_Management_System
{
    class Demo
    {
        public void Execute()
        {
            EmployeeService service = new EmployeeService();

            service.AddEmployee();

            service.DisplayEmployees();
        }
    }
}