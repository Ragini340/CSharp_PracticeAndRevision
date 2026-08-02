using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Advanced_Design_Patterns.Observer_Pattern
{
    interface IObserver
    {
        void Update(string message);
    }
}