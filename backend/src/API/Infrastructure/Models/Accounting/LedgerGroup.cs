namespace NovieTech.API.Infrastructure.Models.Accounting
{
    public class LedgerGroup : Common.BaseEntity
    {
        public string LedgerGroupCode { get; set; }
        public string LedgerGroupName { get; set; }
        public string Description { get; set; }
        public string Status { get; set; } = "Active";

        // Navigation properties
        public virtual ICollection<Ledger> Ledgers { get; set; } = new List<Ledger>();
    }
}
