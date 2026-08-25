using C48_G03_OOP03;
using C48_G03_OOP03;
using C48_G03_OOP04;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C48_G03_OOP03
{
    internal class standardShipment : Shipment, ITrackable, IInsurable
    {


        public decimal CalculateInsurance()
        {
            return 0.5m * EstimatedCost;
        }
        public standardShipment(string trackingCode) : base(trackingCode)
        {
        }
        public standardShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }


        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Ready.";
        }
        public override decimal EstimatedCost   // property not function 
        {
            get { return DeliveryFee + (Weight * 5m); }
        }

        public override void printShipmentDetails()
        {
            Console.WriteLine("Standard Shipment Details:\n");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight} kg");
            Console.WriteLine($"Delivery Fee  : ${DeliveryFee}");
            Console.WriteLine($"Estimated Cost: ${EstimatedCost}");
        }
    }
}