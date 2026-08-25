using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C48_G03_OOP04
{
    internal class Driver
    {
        public int deiverId { get; set; }
        public string fullName { get; set; }
        public int PhoneNumber { get; set; }

        public Driver(int deiverId, string fullName, int phoneNumber)
        {
            this.deiverId = deiverId;
            this.fullName = fullName;
            PhoneNumber = phoneNumber;
        }



    }
}
