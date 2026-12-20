using C50_GSatTue_OOP04.Classes;
using C50_GSatTue_OOP04.Interfaces;
using C50_GSatTue_OOP04.Structs;
using System.Diagnostics.Contracts;
using System.Threading.Channels;

namespace C50_GSatTue_OOP04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01 — Theoretical Question

            #region Q1 Abstraction

            // a] It means hiding complex implementation details
            //    and showing only the essential features of an object.
            //    It focuses on what an object does, rather than how it does it.

            // b] 1. Reduces Complexity: Hides complex implementation details.
            //    2. Improves Security: Hides internal implementation and exposes only necessary operations.
            //    3. Improves Maintainability: Allows implementation details to change without affecting the code that uses the object.
            //    4. Promotes Reusability: Provides clear contracts that different classes can implement in their own ways.

            #endregion

            #region Q2 Abstract Classes vs. Interfaces

            // a]  An Abstract Class is a class that cannot be instantiated directly.
            //     It can contain abstract methods (without implementation),
            //     concrete methods (with implementation), fields, properties, and constructors.
            //     An Interface defines a contract that a class must follow.
            //     It specifies members that implementing classes must provide.

            // b]  We choose an Interface when unrelated classes need to share the same behavior
            //     or contract without sharing a common base class.

            // c]  No,C# does not support multiple class inheritance,
            //     but a class can implement multiple interfaces.

            #endregion

            #endregion


            StandardShipment standard = new StandardShipment("SH001", "LapTop", 8, 50, new DeliveryAddress("Cairo", "el-tahrir", 15));
            ExpressShipment express = new ExpressShipment("SH002", "TV", 10, 60, 30, new DeliveryAddress("Assuit", "el-gomhoria", 5));
            InternationalShipment international = new InternationalShipment("SH003", "OPPO-Reno 22", 5, 70, 100, "Italy", new DeliveryAddress("Milano", "el-lazania", 16));

            DeliveryCenter center = new DeliveryCenter();


            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);



            Console.WriteLine("================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("================================");
            Console.WriteLine();


            center.PrintAllShipments();
            Console.WriteLine();
            Console.WriteLine();

            Console.WriteLine("================================");
            Console.WriteLine("Tracking Status");
            Console.WriteLine("================================");
            Console.WriteLine();
            center.PrintTrackingStatuses();
            Console.WriteLine("================================");
            Console.WriteLine();
            Console.WriteLine();


            Console.WriteLine("================================");
            Console.WriteLine("Insurance");
            Console.WriteLine("================================");
            Console.WriteLine();
            Console.Write("Standard Shipment Insurance :");
            DeliveryReport.PrintInsurance(standard);
            Console.Write("Express Shipment Insurance :");
            DeliveryReport.PrintInsurance(express);
            Console.Write("International Shipment Insurance :");
            DeliveryReport.PrintInsurance(international);
            Console.WriteLine("================================");


            ITrackable[] trackableShipments =
            {
                standard,
                express,
                international
            };


            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine("Tracking Status (Interface Polymorphism)");
            Console.WriteLine("==========================================");

            foreach (ITrackable shipment in trackableShipments)
            {
                Console.WriteLine(shipment.GetTrackingStatus());
            }


            Console.WriteLine("==========================================");
            Console.WriteLine("Insurance (Interface Polymorphism)");
            Console.WriteLine("==========================================");
            IInsurable[] insurableShipments =
            {
                standard,
                express,
                international
            };

            foreach (IInsurable shipment in insurableShipments)
            {
                Console.WriteLine(shipment.CalculateInsurance());
            }

          
        }
    }
}
