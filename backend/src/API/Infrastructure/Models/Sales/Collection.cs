namespace NovieTech.API.Infrastructure.Models.Sales
{
    public class Collection : Common.BaseEntity
    {
        public string CollectionNo { get; set; }
        public int CustomerId { get; set; }
        public int BranchId { get; set; }
        public DateTime CollectionDate { get; set; }
        public decimal CollectionAmount { get; set; }
        public string CollectionType { get; set; } = "FullCollection"; // FullCollection, PartialCollection, AdvanceCollection
        public string PaymentMethod { get; set; }
        public string ReferenceNumber { get; set; }
        public string Remarks { get; set; }
        public string Status { get; set; } = "Completed";

        // Navigation properties
        public virtual Customer Customer { get; set; }
        public virtual Common.Branch Branch { get; set; }
    }
}
