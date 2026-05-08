namespace NovieTech.API.Infrastructure.Models.Sales
{
    public class Customer : Common.BaseEntity
    {
        public string CustomerCode { get; set; }
        public string CustomerName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string CustomerType { get; set; } = "Retail"; // Retail, Wholesale, Corporate
        public string BillingAddress { get; set; }
        public string ShippingAddress { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string PinCode { get; set; }
        public decimal CreditLimit { get; set; }
        public decimal AvailableCredit { get; set; }
        public decimal TotalOutstanding { get; set; }
        public string Status { get; set; } = "Active";

        // Navigation properties
        public virtual ICollection<SalesOrder> SalesOrders { get; set; } = new List<SalesOrder>();
        public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
        public virtual ICollection<Collection> Collections { get; set; } = new List<Collection>();
    }
}
