using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Advanced_Design_Patterns.Bridge_Pattern
{
    class Demo
    {
        public void Execute()
        {
            Message message = new TextMessage(new EmailSender());

            message.Send();
        }
    }
}