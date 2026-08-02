using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Advanced_Design_Patterns.Mediator_Pattern
{
    class MediatorDemo
    {
        public void Execute()
        {
            ChatMediator mediator = new ChatMediator();

            User ragini = new User(mediator, "Ragini");
            User raginisingh = new User(mediator, "Ragini Singh");

            mediator.User1 = ragini;
            mediator.User2 = raginisingh;

            ragini.Send("Hello Ragini Singh");
        }
    }
}