using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Authentication_Authorization.JWT_Authentication
{
    class Demo
    {
        public void Execute()
        {
            AuthService service = new AuthService();

            bool result = service.Authenticate("admin", "123");

            Console.WriteLine(result ? "Authentication Successful" : "Invalid User");
        }
    }
}