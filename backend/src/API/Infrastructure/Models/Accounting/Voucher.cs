namespace NovieTech.API.Infrastructure.Models.Accounting
{
    public class Voucher : Common.BaseEntity
    {
        public string VoucherNo { get; set; }
        public int VoucherTypeId { get; set; }
        public DateTime VoucherDate { get; set; }
        public int BranchId { get; set; }
        public string Description { get; set; }
        public decimal TotalDebit { get; set; }
        public decimal TotalCredit { get; set; }
        public string Status { get; set; } = "Draft"; // Draft, Posted, Cancelled
        public int CreatedById { get; set; }
        public int? ApprovedById { get; set; }
        public DateTime? ApprovalDate { get; set; }

        // Navigation properties
        public virtual VoucherType VoucherType { get; set; }
        public virtual Common.Branch Branch { get; set; }
        public virtual ICollection<VoucherEntry> Entries { get; set; } = new List<VoucherEntry>();
    }
}
