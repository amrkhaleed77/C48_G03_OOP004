using C48_G03_OOP04;
using C48_G03_OOP04;
using C48_G03_OOP04;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C48_G03_OOP04
{
    internal class ExpressShipment : Shipment, ITrackable, IInsurable
    {



        public decimal CalculateInsurance()
        {
            return 0.8m * EstimatedCost;
        }

        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Out for Delivery.";
        }

        private decimal ExtraFee { get; set; }

        public decimal extFee
        {
            get
            {
                return ExtraFee;
            }
            set
            {
                if (value > 0)
                    ExtraFee = value;
            }
        }

        public ExpressShipment(string trackingCode) : base(trackingCode)
        {
        }

        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }

        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + ExtraFee;
            }
        }

        public override void printShipmentDetails()
        {
            Console.WriteLine("Express Shipment Details:\n");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight} kg");
            Console.WriteLine($"Delivery Fee  : ${DeliveryFee}");
            Console.WriteLine($"Extra Fee     : ${ExtraFee}");
            Console.WriteLine($"Estimated Cost: ${EstimatedCost}");
        }

    }
}
