using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Real_Time_Project_Scenarios.Insurance_Quote_Engine
{
    class QuoteService
    {
        public decimal Calculate(decimal premium, decimal tax)
        {
            return premium + tax;
        }
    }
}