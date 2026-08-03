using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Clean_Architecture.MediatR_Pattern
{
    public class Mediator
    {
        public void Send(CreateEmployeeRequest request)
        {
            Console.WriteLine($"Mediator handled {request.Name}");
        }
    }
}