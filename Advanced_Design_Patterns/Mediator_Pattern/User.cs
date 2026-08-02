using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Advanced_Design_Patterns.Mediator_Pattern
{
    class User
    {
        private readonly IMediator mediator;

        public string Name { get; }

        public User(IMediator mediator, string name)
        {
            this.mediator = mediator;
            Name = name;
        }

        public void Send(string message)
        {
            mediator.Send(message, this);
        }

        public void Receive(string message)
        {
            Console.WriteLine($"{Name} received: {message}");
        }
    }
}