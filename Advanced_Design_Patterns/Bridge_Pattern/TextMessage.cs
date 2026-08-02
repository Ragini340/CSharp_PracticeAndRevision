using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Advanced_Design_Patterns.Bridge_Pattern
{
    class TextMessage : Message
    {
        public TextMessage(IMessageSender sender) : base(sender)
        {
        }

        public override void Send()
        {
            sender.Send("Bridge Pattern");
        }
    }
}