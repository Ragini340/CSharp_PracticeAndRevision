using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Authentication_Authorization.Secure_Employee_API
{
    class Demo
    {
        public void Execute()
        {
            EmployeeService service = new EmployeeService();

            service.GetEmployees("Admin");
        }
    }
}