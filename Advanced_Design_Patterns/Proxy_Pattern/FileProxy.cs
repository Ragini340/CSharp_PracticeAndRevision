using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Advanced_Design_Patterns.Proxy_Pattern
{
    class FileProxy : IFile
    {
        private readonly RealFile file = new RealFile();

        public void Open()
        {
            Console.WriteLine("Checking Access.");
            file.Open();
        }
    }
}