using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Clean_Architecture.Repository_Pattern
{
    public class Demo
    {
        public void Execute()
        {
            EmployeeRepository repository = new EmployeeRepository();

            repository.Add(new Employee
            {
                Id = 1,
                Name = "Ragini"
            });

            Console.WriteLine(repository.GetAll().Count);
        }
    }
}