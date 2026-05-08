namespace NovieTech.API.Core.DTOs.Accounting
{
    public class VoucherDto
    {
        public int VoucherId { get; set; }
        public string VoucherNo { get; set; }
        public int VoucherTypeId { get; set; }
        public string VoucherType { get; set; }
        public DateTime VoucherDate { get; set; }
        public int BranchId { get; set; }
        public string Description { get; set; }
        public decimal TotalDebit { get; set; }
        public decimal TotalCredit { get; set; }
        public string Status { get; set; }
        public List<VoucherEntryDto> Entries { get; set; } = new List<VoucherEntryDto>();
    }

    public class VoucherEntryDto
    {
        public int VoucherEntryId { get; set; }
        public int LedgerId { get; set; }
        public string LedgerName { get; set; }
        public int? SubLedgerId { get; set; }
        public string EntryType { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; }
    }

    public class CreateVoucherRequest
    {
        public int VoucherTypeId { get; set; }
        public DateTime VoucherDate { get; set; }
        public int BranchId { get; set; }
        public string Description { get; set; }
        public List<VoucherEntryRequest> Entries { get; set; } = new List<VoucherEntryRequest>();
    }

    public class VoucherEntryRequest
    {
        public int LedgerId { get; set; }
        public int? SubLedgerId { get; set; }
        public string EntryType { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; }
    }
}
