using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Clean_Architecture.Unit_Of_Work_Pattern
{
    public class UnitOfWork : IUnitOfWork
    {
        public void Commit()
        {
            Console.WriteLine("Changes Saved");
        }
    }
}