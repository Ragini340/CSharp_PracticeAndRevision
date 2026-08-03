using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Clean_Architecture.MediatR_Pattern
{
    public class Demo
    {
        public void Execute()
        {
            Mediator mediator = new Mediator();

            mediator.Send(new CreateEmployeeRequest
            {
                Name = "Ragini"
            });
        }
    }
}