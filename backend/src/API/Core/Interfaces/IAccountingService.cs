using NovieTech.API.Core.DTOs.Accounting;
using NovieTech.API.Core.DTOs.Common;

namespace NovieTech.API.Core.Interfaces
{
    public interface IAccountingService
    {
        // Voucher Management
        Task<VoucherDto> CreateVoucherAsync(CreateVoucherRequest request, CancellationToken cancellationToken = default);
        Task<PaginatedResponse<VoucherDto>> GetVouchersAsync(int page, int pageSize, int? voucherTypeId = null, int? branchId = null, DateTime? fromDate = null, DateTime? toDate = null, CancellationToken cancellationToken = default);
        Task<VoucherDetailDto> GetVoucherByIdAsync(int voucherId, CancellationToken cancellationToken = default);

        // Ledger Management
        Task<PaginatedResponse<LedgerDto>> GetLedgersAsync(int page, int pageSize, int? ledgerGroupId = null, string ledgerType = null, CancellationToken cancellationToken = default);
        Task<LedgerBalanceDto> GetLedgerBalanceAsync(int ledgerId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);

        // Reports
        Task<TrialBalanceDto> GenerateTrialBalanceAsync(DateTime asOfDate, int? branchId = null, CancellationToken cancellationToken = default);
    }

    public class VoucherDetailDto
    {
        public int VoucherId { get; set; }
        public string VoucherNo { get; set; }
        public int VoucherTypeId { get; set; }
        public string VoucherType { get; set; }
        public DateTime VoucherDate { get; set; }
        public int BranchId { get; set; }
        public string Description { get; set; }
        public List<VoucherEntryInfo> Entries { get; set; } = new List<VoucherEntryInfo>();
        public decimal TotalDebit { get; set; }
        public decimal TotalCredit { get; set; }
        public string Status { get; set; }
    }

    public class VoucherEntryInfo
    {
        public int VoucherEntryId { get; set; }
        public int LedgerId { get; set; }
        public string LedgerName { get; set; }
        public int? SubLedgerId { get; set; }
        public string SubLedgerName { get; set; }
        public string EntryType { get; set; } // Debit, Credit
        public decimal Amount { get; set; }
        public string Narration { get; set; }
    }
}
