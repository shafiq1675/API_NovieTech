namespace NovieTech.API.Infrastructure.Models.Sales
{
    public class SalesOrderItem : Common.BaseEntity
    {
        public int SalesOrderId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Discount { get; set; }
        public decimal Amount { get; set; }

        // Navigation properties
        public virtual SalesOrder SalesOrder { get; set; }
        public virtual Inventory.Product Product { get; set; }
    }
}
