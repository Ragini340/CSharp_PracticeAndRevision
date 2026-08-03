using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Real_Time_Project_Scenarios.Complete_Enterprise_Application
{
    interface IRepository
    {
        List<Employee> GetEmployees();
    }
}