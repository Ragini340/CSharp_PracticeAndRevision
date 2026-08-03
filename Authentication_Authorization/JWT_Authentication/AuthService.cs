using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Authentication_Authorization.JWT_Authentication
{
    class AuthService
    {
        public bool Authenticate(string username, string password)
        {
            return username == "admin" && password == "123";
        }
    }
}