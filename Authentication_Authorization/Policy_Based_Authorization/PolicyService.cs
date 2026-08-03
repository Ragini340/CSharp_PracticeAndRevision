using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Authentication_Authorization.Policy_Based_Authorization
{
    class PolicyService
    {
        public bool CanAccess(User user)
        {
            return user.Age >= 18;
        }
    }
}