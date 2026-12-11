using System;

namespace C50_GSat_OOP02
{
    public class StandardShipment : Shipment
    {
        // constructor chaining : initializes all inherited members through the base constructor
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            Console.WriteLine();
            PrintBasicInfo();
            Console.WriteLine($"Estimated Cost : {EstimatedCost} EGP");
        }
    }
}
