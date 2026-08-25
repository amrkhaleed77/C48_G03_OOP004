using C48_G03_OOP04;
using C48_G03_OOP04;
using System;

namespace C48_G03_OOP04
{
    internal class DeliveryCenter
    {
        private string? centername;
        private Shipment[] _shipments;
        public Driver? Driver { get; set; }

        public DeliveryCenter()
        {
            centername = string.Empty;
            Driver = null!;
            _shipments = new Shipment[20];
        }


        public Shipment? this[int index]
        {
            get
            {
                if (index >= 0 && index < _shipments.Length)
                    return _shipments[index];

                return default;
            }
            set
            {
                if (index >= 0 && index < _shipments.Length)
                    _shipments[index] = value;
            }
        }

        public Shipment? this[string trackingCode]
        {
            get
            {
                foreach (var shipment in _shipments)
                {
                    if (shipment != null && shipment.TrackingCode == trackingCode)
                        return shipment;
                }

                return default;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] == null)
                {
                    _shipments[i] = shipment;
                    return true;
                }
            }

            return false;
        }

        public bool RemoveShipment(Shipment shipment)
        {
            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] == shipment)
                {
                    _shipments[i] = null!;
                    return true;
                }
            }
            return false;
        }

        public void PrintALLshipment()
        {
            foreach (var shipment in _shipments)
            {
                if (shipment != null)
                {
                    // تعديل اسم الميثود إلى PrintShipment
                    shipment.printShipmentDetails();
                    Console.WriteLine("\n==========================================\n");
                }
            }
        }

        public void PrintTrackingStatuses()
        {
            Console.WriteLine("=== Tracking Statuses ===");
            foreach (Shipment shipment in _shipments)
            {
                if (shipment is ITrackable trackableShipment)
                {
                    Console.WriteLine(trackableShipment.GetTrackingStatus());
                }
            }
        }
    }
}