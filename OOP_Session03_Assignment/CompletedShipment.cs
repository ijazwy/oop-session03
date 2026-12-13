using System;

namespace OOP_Session03_Assignment
{
    // Sealed class: inheritance stops here. No other class can derive from CompletedShipment.
    public sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Completed Shipment");
            base.PrintShipment();
        }
    }
}
