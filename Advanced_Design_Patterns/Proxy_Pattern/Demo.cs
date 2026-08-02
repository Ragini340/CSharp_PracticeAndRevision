using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Advanced_Design_Patterns.Proxy_Pattern
{
    class Demo
    {
        public void Execute()
        {
            IFile file = new FileProxy();

            file.Open();
        }
    }
}