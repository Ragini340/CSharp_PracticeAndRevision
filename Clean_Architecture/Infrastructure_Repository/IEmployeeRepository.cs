using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Clean_Architecture.Infrastructure_Repository
{
    public interface IEmployeeRepository
    {
        List<Employee> GetAll();
    }
}