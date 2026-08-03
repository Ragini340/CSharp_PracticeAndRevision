using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Authentication_Authorization.Claims_Based_Authorization
{
    class Demo
    {
        public void Execute()
        {
            User user = new User();

            user.Claims.Add("Employee.Read");

            new ClaimService().Check(user);
        }
    }
}