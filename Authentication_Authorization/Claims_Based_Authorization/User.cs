using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Authentication_Authorization.Claims_Based_Authorization
{
    class User
    {
        public List<string> Claims { get; set; }
        = new List<string>();
    }
}