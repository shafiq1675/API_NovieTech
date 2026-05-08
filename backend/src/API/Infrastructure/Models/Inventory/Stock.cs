namespace NovieTech.API.Infrastructure.Models.Inventory
{
    public class Stock : Common.BaseEntity
    {
        public int ProductId { get; set; }
        public int BranchId { get; set; }
        public int CurrentQuantity { get; set; }
        public int ReservedQuantity { get; set; }
        public int AvailableQuantity { get; set; }
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual Product Product { get; set; }
        public virtual Common.Branch Branch { get; set; }
    }
}
