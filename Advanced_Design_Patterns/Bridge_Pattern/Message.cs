using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Advanced_Design_Patterns.Bridge_Pattern
{
    abstract class Message
    {
        protected readonly IMessageSender sender;

        protected Message(IMessageSender sender)
        {
            this.sender = sender;
        }

        public abstract void Send();
    }
}