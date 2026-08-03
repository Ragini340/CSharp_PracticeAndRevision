using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Real_Time_Project_Scenarios.Payment_Gateway_Integration
{
    class PaymentService
    {
        private readonly IPaymentGateway gateway;

        public PaymentService(IPaymentGateway gateway)
        {
            this.gateway = gateway;
        }

        public void Process()
        {
            gateway.Pay(3500);
        }
    }
}