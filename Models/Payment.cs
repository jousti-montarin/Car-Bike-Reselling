namespace Car___Bike_Reselling.Models
{
    public class Payment
    {
        public int PaymentId { get; set; }
        public int OrderId { get; set; }
        public string Method { get; set; } = string.Empty; // Cash, Card, BankTransfer, MobileBanking
        public decimal Amount { get; set; }
        public string Status { get; set; } = "Pending"; // Pending, Paid, Failed, Refunded
        public DateTime? PaidAt { get; set; }
    }
}
