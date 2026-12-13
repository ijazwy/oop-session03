using System;

namespace OOP_Session03_Assignment
{
    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            string destinationCountry,
            decimal customsFee)
            : base(
                trackingCode,
                description,
                weight,
                deliveryFee,
                destination,
                destinationCountry,
                customsFee)
        {
        }

        // Sealed override: a class that inherits from this one cannot override the report again.
        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine("Priority Customs Report");
            base.GenerateCustomsReport();
        }
    }
}
