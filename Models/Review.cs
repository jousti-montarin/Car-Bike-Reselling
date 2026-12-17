namespace Car___Bike_Reselling.Models
{
    public class Review
    {
        public int ReviewId { get; set; }
        public int VehicleId { get; set; }
        public int CustomerId { get; set; }
        public byte Rating { get; set; } // 1-5
        public string? Comment { get; set; }
        public string? AdminReply { get; set; }
        public bool IsVisible { get; set; } = true;
        public DateTime CreatedAt { get; set; }
    }
}
