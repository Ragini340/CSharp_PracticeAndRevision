using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Real_Time_Project_Scenarios.ECommerce_Order_Management
{
    class OrderService
    {
        public void PlaceOrder()
        {
            Order order = new Order
            {
                OrderId = 101,
                Amount = 2500
            };

            Console.WriteLine($"Order {order.OrderId} Created");
        }
    }
}