using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Authentication_Authorization.ASP_DotNET_Core_Identity
{
    class IdentityService
    {
        public void Register(string user)
        {
            Console.WriteLine($"{user} Registered");
        }

        public void Login(string user)
        {
            Console.WriteLine($"{user} Logged In");
        }
    }
}