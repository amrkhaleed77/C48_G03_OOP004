using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace C48_G03_OOP04
{
    internal struct DeliveryAddress
    {

        public string City;
        public int BuildingNumber;
        public string Street;

        public DeliveryAddress(string city, int buildingNumber, string street)
        {
            City = city;
            BuildingNumber = buildingNumber;
            Street = street;
        }
        public string GetFullAddress()
        {

            return $"{Street} {BuildingNumber}, {City}";
        }

    }
}
