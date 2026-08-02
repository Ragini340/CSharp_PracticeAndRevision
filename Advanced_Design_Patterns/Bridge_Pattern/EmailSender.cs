using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Advanced_Design_Patterns.Bridge_Pattern
{
    class EmailSender : IMessageSender
    {
        public void Send(string message)
        {
            Console.WriteLine($"Email: {message}");
        }
    }
}