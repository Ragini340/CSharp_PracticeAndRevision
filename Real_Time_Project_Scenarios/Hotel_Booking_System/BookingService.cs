using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Real_Time_Project_Scenarios.Hotel_Booking_System
{
    class BookingService
    {
        public void BookRoom()
        {
            Booking booking = new Booking
            {
                GuestName = "Ragini",
                RoomNo = 205
            };

            Console.WriteLine("Room Booked Successfully");
        }
    }
}