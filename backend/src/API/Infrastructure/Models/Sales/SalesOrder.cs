namespace NovieTech.API.Infrastructure.Models.Sales
{
    public class SalesOrder : Common.BaseEntity
    {
        public string SalesOrderNo { get; set; }
        public int CustomerId { get; set; }
        public int BranchId { get; set; }
        public int SalesUserId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal NetAmount { get; set; }
        public string Notes { get; set; }
        public string Status { get; set; } = "Pending"; // Pending, Confirmed, Invoiced, Cancelled

        // Navigation properties
        public virtual Customer Customer { get; set; }
        public virtual Common.Branch Branch { get; set; }
        public virtual ICollection<SalesOrderItem> Items { get; set; } = new List<SalesOrderItem>();
        public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
    }
}
