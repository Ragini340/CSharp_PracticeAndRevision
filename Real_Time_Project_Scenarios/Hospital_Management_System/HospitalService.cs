using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Real_Time_Project_Scenarios.Hospital_Management_System
{
    class HospitalService
    {
        public void RegisterPatient()
        {
            Patient patient = new Patient
            {
                Name = "Ragini",
                Disease = "Fever"
            };

            Console.WriteLine($"{patient.Name} Registered");
        }
    }
}