using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Real_Time_Project_Scenarios.Banking_System
{
    class Demo
    {
        public void Execute()
        {
            BankAccount account = new BankAccount();

            account.Deposit(10000);

            account.Withdraw(3000);

            Console.WriteLine(account.Balance);
        }
    }
}