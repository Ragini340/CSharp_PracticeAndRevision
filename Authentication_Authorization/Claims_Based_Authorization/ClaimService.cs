using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Authentication_Authorization.Claims_Based_Authorization
{
    class ClaimService
    {
        public void Check(User user)
        {
            if (user.Claims.Contains("Employee.Read"))
            {
                Console.WriteLine("Claim Authorized");
            }
            else
            {
                Console.WriteLine("Claim Missing");
            }
        }
    }
}