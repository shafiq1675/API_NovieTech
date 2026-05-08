namespace NovieTech.API.Infrastructure.Models.Accounting
{
    public class VoucherEntry : Common.BaseEntity
    {
        public int VoucherId { get; set; }
        public int LedgerId { get; set; }
        public int? SubLedgerId { get; set; }
        public string EntryType { get; set; } = "Debit"; // Debit, Credit
        public decimal Amount { get; set; }
        public string Description { get; set; }

        // Navigation properties
        public virtual Voucher Voucher { get; set; }
        public virtual Ledger Ledger { get; set; }
    }
}
