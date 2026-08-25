using C48_G03_OOP03;
using C48_G03_OOP03;
using C48_G03_OOP04;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using System.Threading.Tasks;

namespace C48_G03_OOP04
{
    internal class InternationalShipment : Shipment, ITrackable, IInsurable

    {
        public decimal CalculateInsurance()
        {
            return 0.12m * EstimatedCost;
        }

        private string customsDeclaration;

        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} has been Delivered.";
        }

        private string DestinationCountry { get; set; }

        private decimal CustomsFee { get; set; }

        public InternationalShipment(string trackingCode) : base(trackingCode)
        {
        }

        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            destCountry = destinationCountry;
            customfee = customsFee;
        }

        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string customsDeclaration) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            this.customsDeclaration = customsDeclaration;
        }

        public string destCountry
        {
            get { return DestinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    DestinationCountry = value;
            }
        }

        public decimal customfee
        {
            get
            {
                return CustomsFee;
            }
            set
            {
                if (value >= 0)
                    CustomsFee = value;
            }
        }

        public override decimal EstimatedCost
        {
            get
            {
                return base.DeliveryFee + (Weight * 5) + CustomsFee;
                ;
            }
        }

        public override void printShipmentDetails()
        {
            Console.WriteLine("International Shipment Details:\n");
            Console.WriteLine($"Tracking Code      : {TrackingCode}");
            Console.WriteLine($"Description        : {Description}");
            Console.WriteLine($"Weight             : {Weight} kg");
            Console.WriteLine($"Delivery Fee       : ${DeliveryFee}");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Estimated Cost     : $  {EstimatedCost}");
            Console.WriteLine($"Customs Fee        : {CustomsFee}");
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine("1. Customs Report for International Shipment");
        }



    }
}
