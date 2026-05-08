namespace NovieTech.API.Infrastructure.Models.Accounting
{
    public class Ledger : Common.BaseEntity
    {
        public string LedgerCode { get; set; }
        public string LedgerName { get; set; }
        public int LedgerGroupId { get; set; }
        public string LedgerType { get; set; } = "General"; // General, Bank, Cash, etc.
        public decimal OpeningBalance { get; set; }
        public decimal CurrentBalance { get; set; }
        public string Status { get; set; } = "Active";

        // Navigation properties
        public virtual LedgerGroup LedgerGroup { get; set; }
        public virtual ICollection<VoucherEntry> VoucherEntries { get; set; } = new List<VoucherEntry>();
    }
}
