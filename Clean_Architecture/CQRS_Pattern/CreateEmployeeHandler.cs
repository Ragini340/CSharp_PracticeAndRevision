using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Clean_Architecture.CQRS_Pattern
{
    public class CreateEmployeeHandler
    {
        public void Handle(CreateEmployeeCommand command)
        {
            Console.WriteLine($"Employee {command.Name} Created");
        }
    }
}