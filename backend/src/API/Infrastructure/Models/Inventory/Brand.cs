namespace NovieTech.API.Infrastructure.Models.Inventory
{
    public class Brand : Common.BaseEntity
    {
        public string BrandCode { get; set; }
        public string BrandName { get; set; }
        public string Description { get; set; }
        public string Status { get; set; } = "Active";

        // Navigation properties
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
