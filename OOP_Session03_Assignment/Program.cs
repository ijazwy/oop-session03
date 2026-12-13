using System;

namespace OOP_Session03_Assignment
{
    internal class Program
    {
        // Theoretical part is solved in Theortical_Part.docx
        static void Main(string[] args)
        {
            // a. The driver exists on its own before any center is created.
            Driver driver = new Driver(1, "Ahmed Mohamed", "01012345678");

            // b. Create a delivery center.
            DeliveryCenter deliveryCenter = new DeliveryCenter();

            // c. Aggregation: the center uses the driver. It does not create him.
            deliveryCenter.Driver = driver;

            // Each shipment owns its address (composition).
            StandardShipment standardShipment = new StandardShipment(
                "SH001",
                "Laptop",
                3,
                80,
                new DeliveryAddress("Cairo", "Nasr City", 10));

            ExpressShipment expressShipment = new ExpressShipment(
                "SH002",
                "Mobile Phone",
                2,
                60,
                new DeliveryAddress("Giza", "Dokki", 20),
                30);

            InternationalShipment internationalShipment = new InternationalShipment(
                "SH003",
                "Television",
                8,
                120,
                new DeliveryAddress("Alexandria", "Stanley", 30),
                "Germany",
                100);

            // g. Add all shipments to the delivery center.
            deliveryCenter.AddShipment(standardShipment);
            deliveryCenter.AddShipment(expressShipment);
            deliveryCenter.AddShipment(internationalShipment);

            // h. One loop, no type checks. Each object prints itself.
            deliveryCenter.PrintAllShipments();

            Console.WriteLine("==========================================");
            Console.WriteLine("Printing Using DeliveryHelper...");
            DeliveryHelper.PrintShipmentDetails(standardShipment);
            DeliveryHelper.PrintShipmentDetails(expressShipment);
            DeliveryHelper.PrintShipmentDetails(internationalShipment);

            Console.WriteLine("==========================================");
            Console.WriteLine("Updating Weight...");
            Console.WriteLine("Original Weight : " + standardShipment.Weight + " KG");
            standardShipment.UpdateWeight(5);
            Console.WriteLine("Updated Weight : " + standardShipment.Weight + " KG");
            standardShipment.UpdateWeight(5, 0.5m);
            Console.WriteLine("Updated Weight After Packing : " + standardShipment.Weight + " KG");

            Console.WriteLine("==========================================");
            Console.WriteLine("Printing Using Shipment[]...");

            // k. Mixed array. The loop calls one method; each override still runs.
            Shipment[] shipments = new Shipment[]
            {
                standardShipment,
                expressShipment,
                internationalShipment
            };

            for (int i = 0; i < shipments.Length; i++)
            {
                shipments[i].PrintShipment();
            }

            Console.WriteLine("==========================================");

            // l. CompletedShipment is sealed, so this would not compile:
            //    class ArchivedShipment : CompletedShipment { }
            //
            //    GenerateCustomsReport is virtual on InternationalShipment.
            //    PriorityInternationalShipment overrides it and seals that override,
            //    so a further child cannot override GenerateCustomsReport again.
            DemonstrateSealedMembers();
        }

        static void DemonstrateSealedMembers()
        {
            Console.WriteLine("Sealed Class And Sealed Method...");

            CompletedShipment completedShipment = new CompletedShipment(
                "SH004",
                "Documents",
                1,
                40,
                new DeliveryAddress("Cairo", "Downtown", 4));

            completedShipment.PrintShipment();

            InternationalShipment priorityShipment = new PriorityInternationalShipment(
                "SH005",
                "Medical Equipment",
                4,
                150,
                new DeliveryAddress("Cairo", "Airport Road", 5),
                "France",
                80);

            // The reference type is InternationalShipment. The sealed override still runs.
            priorityShipment.GenerateCustomsReport();
            Console.WriteLine("==========================================");
        }
    }
}
