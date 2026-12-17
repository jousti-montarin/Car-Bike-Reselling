namespace Car___Bike_Reselling.Models
{
    public class Vehicle
    {
        public int VehicleId { get; set; }
        public int FranchiseId { get; set; }
        public int BrandId { get; set; }
        public string VehicleType { get; set; } = string.Empty; // Car, Bike
        public string Model { get; set; } = string.Empty;
        public int ManufactureYear { get; set; }
        public decimal Price { get; set; }
        public int Mileage { get; set; }
        public string FuelType { get; set; } = string.Empty;
        public string Transmission { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public string Condition { get; set; } = string.Empty;
        public string RegistrationNo { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public string Status { get; set; } = "Available"; // Available, Reserved, Sold
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }
    }
}
