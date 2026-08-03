using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Authentication_Authorization.Validate_JWT_Token
{
    class Demo
    {
        public void Execute()
        {
            JwtValidator validator = new JwtValidator();

            Console.WriteLine(validator.Validate("ABC123TOKEN"));
        }
    }
}