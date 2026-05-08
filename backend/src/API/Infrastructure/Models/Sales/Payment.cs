namespace NovieTech.API.Infrastructure.Models.Sales
{
    public class Payment : Common.BaseEntity
    {
        public string PaymentNo { get; set; }
        public int InvoiceId { get; set; }
        public int CustomerId { get; set; }
        public DateTime PaymentDate { get; set; }
        public string PaymentMethod { get; set; } = "Cash"; // Cash, Check, Card, BankTransfer, Online
        public decimal PaymentAmount { get; set; }
        public string ReferenceNumber { get; set; }
        public string Status { get; set; } = "Completed"; // Pending, Completed, Failed, Cancelled

        // Navigation properties
        public virtual Invoice Invoice { get; set; }
        public virtual Customer Customer { get; set; }
    }
}
