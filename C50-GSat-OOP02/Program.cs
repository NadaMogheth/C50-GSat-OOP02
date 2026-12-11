using System;

namespace C50_GSat_OOP02
{
    internal class Program
    {
        static DeliveryAddress ReadAddress()
        {
            Console.Write("City : ");
            string city = Console.ReadLine()!;

            Console.Write("Street : ");
            string street = Console.ReadLine()!;

            Console.Write("Building Number : ");
            int building = int.Parse(Console.ReadLine()!);

            return new DeliveryAddress(city, street, building);
        }

        static void Main(string[] args)
        {
            #region Part01 Question01
            /*
             a) Class is a reference type (stored in the heap, copy = copy of the reference, supports inheritance,
                can be null). Struct is a value type (copy = new independent copy, no inheritance, can't be null).
             b) Classes are better for large applications because they support inheritance and polymorphism,
                they are not copied every time we pass them (better for big objects), and several variables
                can share and update the same object.
            */
            #endregion

            #region Part01 Question02
            /*
             a) Parent class : Shipment
             b) Child class  : ExpressShipment
             c) ExpressShipment inherits the accessible members of Shipment (public/protected) : TrackingCode.
                (private members are not accessible and constructors are not inherited)
             d) Inheritance is better than duplicating code because we write the common code once (reuse),
                it is easier to maintain (change in one place), and it reduces mistakes.
            */
            #endregion

            #region Part02 Console Application

            Console.WriteLine("Enter Delivery Center Name : ");
            DeliveryCenter center = new DeliveryCenter(Console.ReadLine()!);

            // ---------- Standard ----------
            Console.WriteLine();
            Console.WriteLine("----- Standard Shipment -----");
            Console.Write("Tracking Code : ");
            string code1 = Console.ReadLine()!;
            Console.Write("Description : ");
            string desc1 = Console.ReadLine()!;
            Console.Write("Weight : ");
            decimal weight1 = decimal.Parse(Console.ReadLine()!);
            Console.Write("Delivery Fee : ");
            decimal fee1 = decimal.Parse(Console.ReadLine()!);
            DeliveryAddress address1 = ReadAddress();
            StandardShipment standard = new StandardShipment(code1, desc1, weight1, fee1, address1);

            // ---------- Express ----------
            Console.WriteLine();
            Console.WriteLine("----- Express Shipment -----");
            Console.Write("Tracking Code : ");
            string code2 = Console.ReadLine()!;
            Console.Write("Description : ");
            string desc2 = Console.ReadLine()!;
            Console.Write("Weight : ");
            decimal weight2 = decimal.Parse(Console.ReadLine()!);
            Console.Write("Delivery Fee : ");
            decimal fee2 = decimal.Parse(Console.ReadLine()!);
            Console.Write("Extra Fee : ");
            decimal extraFee = decimal.Parse(Console.ReadLine()!);
            DeliveryAddress address2 = ReadAddress();
            ExpressShipment express = new ExpressShipment(code2, desc2, weight2, fee2, address2, extraFee);

            // ---------- International ----------
            Console.WriteLine();
            Console.WriteLine("----- International Shipment -----");
            Console.Write("Tracking Code : ");
            string code3 = Console.ReadLine()!;
            Console.Write("Description : ");
            string desc3 = Console.ReadLine()!;
            Console.Write("Weight : ");
            decimal weight3 = decimal.Parse(Console.ReadLine()!);
            Console.Write("Delivery Fee : ");
            decimal fee3 = decimal.Parse(Console.ReadLine()!);
            Console.Write("Destination Country : ");
            string country = Console.ReadLine()!;
            Console.Write("Customs Fee : ");
            decimal customsFee = decimal.Parse(Console.ReadLine()!);
            DeliveryAddress address3 = ReadAddress();
            InternationalShipment international = new InternationalShipment(code3, desc3, weight3, fee3, address3, country, customsFee);

            // ---------- Add ----------
            Console.WriteLine();
            if (center.AddShipment(standard)) Console.WriteLine("Shipment Added Successfully.");
            if (center.AddShipment(express)) Console.WriteLine("Shipment Added Successfully.");
            if (center.AddShipment(international)) Console.WriteLine("Shipment Added Successfully.");

            // ---------- Print all ----------
            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine($"Delivery Center : {center.CenterName}");
            Console.WriteLine("==========================================");
            center.PrintAllShipments();

            // ---------- Search ----------
            Console.WriteLine("Enter Tracking Code to Search : ");
            Shipment found = center[Console.ReadLine()!];
            if (found != null)
                found.PrintShipment();
            else
                Console.WriteLine("Shipment not found");

            // ---------- Remove ----------
            Console.WriteLine();
            Console.WriteLine("Enter Tracking Code to Remove : ");
            if (center.RemoveShipment(Console.ReadLine()!))
                Console.WriteLine("Shipment Removed Successfully.");
            else
                Console.WriteLine("Shipment not found");

            // ---------- Remaining ----------
            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine("Remaining Shipments");
            Console.WriteLine("==========================================");
            center.PrintAllShipments();

            #endregion
        }
    }
}