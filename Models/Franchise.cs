namespace Car___Bike_Reselling.Models
{
    public class Franchise
    {
        public int FranchiseId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string LicenseNo { get; set; } = string.Empty;
        public decimal CommissionPct { get; set; } = 5.00m;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }
    }
}
