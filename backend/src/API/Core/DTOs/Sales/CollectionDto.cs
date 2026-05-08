namespace NovieTech.API.Core.DTOs.Sales
{
    public class CollectionDto
    {
        public int CollectionId { get; set; }
        public string CollectionNo { get; set; }
        public int CustomerId { get; set; }
        public DateTime CollectionDate { get; set; }
        public decimal CollectionAmount { get; set; }
        public string CollectionType { get; set; }
        public decimal PendingAmount { get; set; }
        public string Status { get; set; }
    }

    public class CreateCollectionRequest
    {
        public int CustomerId { get; set; }
        public decimal CollectionAmount { get; set; }
        public DateTime CollectionDate { get; set; }
        public string CollectionType { get; set; }
        public string PaymentMethod { get; set; }
        public string Remarks { get; set; }
    }
}
