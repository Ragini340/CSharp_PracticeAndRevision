using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Clean_Architecture.CQRS_Pattern
{
    public class Demo
    {
        public void Execute()
        {
            CreateEmployeeHandler handler = new CreateEmployeeHandler();

            handler.Handle(new CreateEmployeeCommand
            {
                Name = "Ragini"
            });
        }
    }
}