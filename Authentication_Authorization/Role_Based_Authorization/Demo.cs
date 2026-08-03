using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Authentication_Authorization.Role_Based_Authorization
{
    class Demo
    {
        public void Execute()
        {
            User user = new User
            {
                Name = "Ragini",
                Role = "Admin"
            };

            AuthorizationService service = new AuthorizationService();

            service.CheckAccess(user);
        }
    }
}