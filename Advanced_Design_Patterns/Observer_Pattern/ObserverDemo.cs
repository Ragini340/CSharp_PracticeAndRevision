using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Advanced_Design_Patterns.Observer_Pattern
{
    class ObserverDemo
    {
        public void Execute()
        {
            Product product = new Product();

            product.Subscribe(new Customer("Ragini"));
            product.Subscribe(new Customer("Ragini Singh"));

            product.Notify("Laptop is Back in Stock");
        }
    }
}