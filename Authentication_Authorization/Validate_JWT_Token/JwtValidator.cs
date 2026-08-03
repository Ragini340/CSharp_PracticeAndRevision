using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Authentication_Authorization.Validate_JWT_Token
{
    class JwtValidator
    {
        public bool Validate(string token)
        {
            return !string.IsNullOrWhiteSpace(token);
        }
    }
}