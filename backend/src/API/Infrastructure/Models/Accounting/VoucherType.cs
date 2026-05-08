namespace NovieTech.API.Infrastructure.Models.Accounting
{
    public class VoucherType : Common.BaseEntity
    {
        public string VoucherTypeCode { get; set; }
        public string VoucherTypeName { get; set; }
        public string Description { get; set; }
        public string Status { get; set; } = "Active";

        // Navigation properties
        public virtual ICollection<Voucher> Vouchers { get; set; } = new List<Voucher>();
    }
}
