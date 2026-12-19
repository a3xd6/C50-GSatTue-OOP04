using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP04.Classes
{
    internal class Driver
    {

        public int DriverId { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }

        public Driver(int driverId, string fullName, string phoneNumber)
        {
            DriverId = driverId;
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }
    }
}
