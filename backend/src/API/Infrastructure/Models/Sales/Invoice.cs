namespace NovieTech.API.Infrastructure.Models.Sales
{
    public class Invoice : Common.BaseEntity
    {
        public string InvoiceNo { get; set; }
        public int SalesOrderId { get; set; }
        public int CustomerId { get; set; }
        public int BranchId { get; set; }
        public DateTime InvoiceDate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal OutstandingAmount { get; set; }
        public string PaymentStatus { get; set; } = "Pending"; // Pending, PartiallyPaid, Paid, Overdue
        public string Notes { get; set; }
        public string Status { get; set; } = "Active";

        // Navigation properties
        public virtual SalesOrder SalesOrder { get; set; }
        public virtual Customer Customer { get; set; }
        public virtual Common.Branch Branch { get; set; }
        public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
