using System;

namespace C50_GSat_OOP02
{
    public class DeliveryCenter
    {
        private Shipment[] _shipments = new Shipment[20];

        public string CenterName { get; set; }

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
        }

        // Integer indexer
        public Shipment this[int index]
        {
            get
            {
                if (index < 0 || index >= _shipments.Length)
                    return null;
                return _shipments[index];
            }
            set
            {
                if (index >= 0 && index < _shipments.Length)
                    _shipments[index] = value;
            }
        }

        // String indexer
        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < _shipments.Length; i++)
                {
                    if (_shipments[i] != null && _shipments[i].TrackingCode == trackingCode)
                        return _shipments[i];
                }
                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < _shipments.Length; i++)
            {
                // empty slot = null
                if (_shipments[i] == null)
                {
                    _shipments[i] = shipment;
                    return true;
                }
            }
            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] != null && _shipments[i].TrackingCode == trackingCode)
                {
                    _shipments[i] = null;
                    return true;
                }
            }
            return false;
        }

        public void PrintAllShipments()
        {
            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] != null)
                {
                    _shipments[i].PrintShipment();
                    Console.WriteLine();
                    Console.WriteLine("----------------------------------------");
                    Console.WriteLine();
                }
            }
        }
    }
}