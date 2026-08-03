using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Real_Time_Project_Scenarios.Payment_Gateway_Integration
{
    class Driver
    {
        public static void Main(string[] args)
        {
            PaymentService service = new PaymentService(new RazorPayGateway());

            service.Process();
        }
    }
}