using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Authentication_Authorization.Generate_JWT_Token
{
    class JwtService
    {
        public string GenerateToken()
        {
            return Guid.NewGuid().ToString();
        }
    }
}