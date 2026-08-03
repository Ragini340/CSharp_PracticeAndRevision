using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Authentication_Authorization.Cookie_Authentication
{
    class Demo
    {
        public void Execute()
        {
            CookieService service = new CookieService();

            service.CreateCookie();
        }
    }
}