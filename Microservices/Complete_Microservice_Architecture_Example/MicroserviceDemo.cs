using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Microservices.Complete_Microservice_Architecture_Example
{
    class MicroserviceDemo
    {
        public void Execute()
        {
            UserService user = new UserService();
            ProductService product = new ProductService();
            OrderService order = new OrderService();
            PaymentService payment = new PaymentService();

            user.Execute();
            product.Execute();
            order.Execute();
            payment.Execute();

            Console.WriteLine();
            Console.WriteLine("All Microservices are communicating successfully.");
        }
    }
}