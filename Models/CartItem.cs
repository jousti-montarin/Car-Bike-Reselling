namespace Car___Bike_Reselling.Models
{
    public class CartItem
    {
        public int CartItemId { get; set; }
        public int CartId { get; set; }
        public int VehicleId { get; set; }
        public DateTime AddedAt { get; set; }
    }
}
