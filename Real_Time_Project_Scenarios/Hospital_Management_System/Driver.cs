using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Real_Time_Project_Scenarios.Hospital_Management_System
{
    class Driver
    {
        public static void Main(string[] args)
        {
            HospitalService service = new HospitalService();

            service.RegisterPatient();
        }
    }
}