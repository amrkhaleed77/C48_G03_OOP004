using C48_G03_OOP04;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C48_G03_OOP04
{
    internal sealed class CompletedShipment : Shipment
    {


        public CompletedShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
             : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }
        public override decimal EstimatedCost
        {
            get { return 30m; }
        }

        public override void printShipmentDetails()
        {
            Console.WriteLine("...");
        }
    }
}