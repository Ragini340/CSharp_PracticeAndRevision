using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Clean_Architecture.Unit_Of_Work_Pattern
{
    public class Demo
    {
        public void Execute()
        {
            IUnitOfWork unit = new UnitOfWork();

            unit.Commit();
        }
    }
}