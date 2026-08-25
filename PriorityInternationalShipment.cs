using C48_G03_OOP03;
using C48_G03_OOP04;
using C48_G03_OOP04;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C48_G03_OOP04
{
    internal class PriorityInternationalShipment : InternationalShipment

    {
        public PriorityInternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string customsDeclaration)
            : base(trackingCode, description, weight, deliveryFee, destination, customsDeclaration)
        {
        }
        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine("1. Customs Report for Priority International Shipment");
        }
    }
}