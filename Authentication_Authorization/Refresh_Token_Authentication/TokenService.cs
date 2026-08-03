using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Authentication_Authorization.Refresh_Token_Authentication
{
    class TokenService
    {
        public string GenerateAccessToken()
        {
            return Guid.NewGuid().ToString();
        }

        public string GenerateRefreshToken()
        {
            return Guid.NewGuid().ToString();
        }
    }
}