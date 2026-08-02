using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Advanced_Design_Patterns.Proxy_Pattern
{
    class RealFile : IFile
    {
        public void Open()
        {
            Console.WriteLine("File Opened");
        }
    }
}