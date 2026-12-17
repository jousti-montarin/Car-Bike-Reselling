namespace Car___Bike_Reselling.Models
{
    public class OrderItem
    {
        public int OrderItemId { get; set; }
        public int OrderId { get; set; }
        public int VehicleId { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
