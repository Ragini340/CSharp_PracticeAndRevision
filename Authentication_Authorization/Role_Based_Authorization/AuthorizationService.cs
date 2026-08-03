using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Authentication_Authorization.Role_Based_Authorization
{
    class AuthorizationService
    {
        public void CheckAccess(User user)
        {
            if (user.Role == "Admin")
            {
                Console.WriteLine("Access Granted");
            }
            else
            {
                Console.WriteLine("Access Denied");
            }
        }
    }
}