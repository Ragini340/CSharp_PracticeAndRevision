using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Authentication_Authorization.Policy_Based_Authorization
{
    class Demo
    {
        public void Execute()
        {
            User user = new User
            {
                Age = 22
            };

            PolicyService service = new PolicyService();

            Console.WriteLine(service.CanAccess(user));
        }
    }
}