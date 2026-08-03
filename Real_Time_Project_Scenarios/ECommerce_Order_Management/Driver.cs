using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Real_Time_Project_Scenarios.ECommerce_Order_Management
{
    class Driver
    {
        public static void Main(string[] args)
        {
            new OrderService().PlaceOrder();
        }
    }
}