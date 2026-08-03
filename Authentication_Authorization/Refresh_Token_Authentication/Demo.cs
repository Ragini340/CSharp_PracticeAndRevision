using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Authentication_Authorization.Refresh_Token_Authentication
{
    class Demo
    {
        public void Execute()
        {
            TokenService service = new TokenService();

            Console.WriteLine("Access Token:");
            Console.WriteLine(service.GenerateAccessToken());

            Console.WriteLine();

            Console.WriteLine("Refresh Token:");
            Console.WriteLine(service.GenerateRefreshToken());
        }
    }
}