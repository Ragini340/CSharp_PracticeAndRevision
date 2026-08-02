using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Advanced_Design_Patterns.Mediator_Pattern
{
    interface IMediator
    {
        void Send(string message, User sender);
    }
}