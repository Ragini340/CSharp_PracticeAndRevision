using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Real_Time_Project_Scenarios.Insurance_Quote_Engine
{
    class Demo
    {
        public void Execute()
        {
            QuoteService service = new QuoteService();

            Console.WriteLine(service.Calculate(5000, 500));
        }
    }
}