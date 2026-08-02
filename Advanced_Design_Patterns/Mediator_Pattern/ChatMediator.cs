using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Advanced_Design_Patterns.Mediator_Pattern
{
    class ChatMediator : IMediator
    {
        public User User1 { get; set; }
        public User User2 { get; set; }

        public void Send(string message, User sender)
        {
            if (sender == User1)
            {
                User2.Receive(message);
            }
            else
            {
                User1.Receive(message);
            }
        }
    }
}