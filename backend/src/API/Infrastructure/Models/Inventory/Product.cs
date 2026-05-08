using NovieTech.API.Infrastructure.Models.Common;
using NovieTech.API.Infrastructure.Models.Sales;

namespace NovieTech.API.Infrastructure.Models.Inventory
{
    public class Product : Common.BaseEntity
    {
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public int CategoryId { get; set; }
        public int? BrandId { get; set; }
        public int? BranchId { get; set; }
        public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }
        public string BarCode { get; set; }
        public int ReorderLevel { get; set; }
        public int ReorderQuantity { get; set; }
        public string Specifications { get; set; } // JSON format
        public string Status { get; set; } = "Active";

        // Navigation properties
        public virtual Category Category { get; set; }
        public virtual Brand Brand { get; set; }
        public virtual Common.Branch Branch { get; set; }
        public virtual ICollection<Stock> Stock { get; set; } = new List<Stock>();
        public virtual ICollection<SalesOrderItem> SalesOrderItems { get; set; } = new List<SalesOrderItem>();
    }
}
