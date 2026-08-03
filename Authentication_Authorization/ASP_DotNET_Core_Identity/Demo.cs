using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Authentication_Authorization.ASP_DotNET_Core_Identity
{
    class Demo
    {
        public void Execute()
        {
            IdentityService service = new IdentityService();

            service.Register("Ragini");

            service.Login("Ragini");
        }
    }
}