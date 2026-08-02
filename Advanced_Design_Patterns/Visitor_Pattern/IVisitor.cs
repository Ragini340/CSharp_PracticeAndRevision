using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Advanced_Design_Patterns.Visitor_Pattern
{
    interface IVisitor
    {
        void Visit(Employee employee);
    }
}