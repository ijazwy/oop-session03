namespace OOP_Session03_Assignment
{
    public static class DeliveryHelper
    {
        // The call is written against Shipment. The override that runs depends on the real object.
        public static void PrintShipmentDetails(Shipment shipment)
        {
            shipment.PrintShipment();
        }
    }
}
