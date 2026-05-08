using Microsoft.EntityFrameworkCore;
using NovieTech.API.Core.DTOs.Accounting;
using NovieTech.API.Core.DTOs.Common;
using NovieTech.API.Core.Interfaces;
using NovieTech.API.Infrastructure.Data;
using NovieTech.API.Infrastructure.Models.Accounting;

namespace NovieTech.API.Infrastructure.Services.Accounting
{
    public class AccountingServiceImpl : IAccountingService
    {
        private readonly AppDbContext _context;
        private readonly IRepository<Voucher> _voucherRepository;
        private readonly IRepository<Ledger> _ledgerRepository;

        public AccountingServiceImpl(AppDbContext context, IRepository<Voucher> voucherRepository,
            IRepository<Ledger> ledgerRepository)
        {
            _context = context;
            _voucherRepository = voucherRepository;
            _ledgerRepository = ledgerRepository;
        }

        #region Voucher Management

        public async Task<VoucherDto> CreateVoucherAsync(NovieTech.API.Core.DTOs.Accounting.CreateVoucherRequest request, CancellationToken cancellationToken = default)
        {
            var voucher = new Voucher
            {
                VoucherTypeId = request.VoucherTypeId,
                VoucherDate = request.VoucherDate,
                BranchId = request.BranchId,
                Description = request.Description,
                VoucherNo = $"V-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().GetHashCode() % 1000:000}",
                Status = "Draft",
                CreatedAt = DateTime.UtcNow
            };

            var totalDebit = 0m;
            var totalCredit = 0m;

            foreach (var entry in request.Entries)
            {
                var voucherEntry = new VoucherEntry
                {
                    VoucherId = voucher.Id,
                    LedgerId = entry.LedgerId,
                    SubLedgerId = entry.SubLedgerId,
                    EntryType = entry.EntryType,
                    Amount = entry.Amount,
                    Description = entry.Description
                };

                voucher.Entries.Add(voucherEntry);

                if (entry.EntryType == "Debit")
                    totalDebit += entry.Amount;
                else
                    totalCredit += entry.Amount;
            }

            if (totalDebit != totalCredit)
                throw new InvalidOperationException("Voucher entries are not balanced");

            voucher.TotalDebit = totalDebit;
            voucher.TotalCredit = totalCredit;

            await _voucherRepository.AddAsync(voucher, cancellationToken);
            await _voucherRepository.SaveAsync(cancellationToken);

            return new VoucherDto
            {
                VoucherId = voucher.Id,
                VoucherNo = voucher.VoucherNo,
                VoucherDate = voucher.VoucherDate,
                VoucherTypeId = voucher.VoucherTypeId,
                BranchId = voucher.BranchId,
                Description = voucher.Description,
                TotalDebit = voucher.TotalDebit,
                TotalCredit = voucher.TotalCredit,
                Status = voucher.Status
            };
        }

        public async Task<PaginatedResponse<VoucherDto>> GetVouchersAsync(int page, int pageSize, int? voucherTypeId = null, int? branchId = null, DateTime? fromDate = null, DateTime? toDate = null, CancellationToken cancellationToken = default)
        {
            var query = _context.Vouchers.AsQueryable();

            if (voucherTypeId.HasValue)
                query = query.Where(v => v.VoucherTypeId == voucherTypeId.Value);

            if (branchId.HasValue)
                query = query.Where(v => v.BranchId == branchId.Value);

            if (fromDate.HasValue)
                query = query.Where(v => v.VoucherDate >= fromDate.Value);

            if (toDate.HasValue)
                query = query.Where(v => v.VoucherDate <= toDate.Value);

            var totalRecords = await query.CountAsync(cancellationToken);
            var vouchers = await query
                .OrderByDescending(v => v.VoucherDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            var voucherDtos = vouchers.Select(v => new VoucherDto
            {
                VoucherId = v.Id,
                VoucherNo = v.VoucherNo,
                VoucherTypeId = v.VoucherTypeId,
                BranchId = v.BranchId,
                VoucherDate = v.VoucherDate,
                Description = v.Description,
                TotalDebit = v.TotalDebit,
                TotalCredit = v.TotalCredit,
                Status = v.Status
            }).ToList();

            return new PaginatedResponse<VoucherDto>
            {
                Data = voucherDtos,
                Pagination = new PaginationInfo
                {
                    Page = page,
                    PageSize = pageSize,
                    TotalRecords = totalRecords,
                    TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize)
                }
            };
        }

        public async Task<VoucherDetailDto> GetVoucherByIdAsync(int voucherId, CancellationToken cancellationToken = default)
        {
            var voucher = await _context.Vouchers
                .Include(v => v.Entries)
                .Include(v => v.VoucherType)
                .FirstOrDefaultAsync(v => v.Id == voucherId, cancellationToken);

            if (voucher == null)
                throw new KeyNotFoundException($"Voucher with ID {voucherId} not found");

            return new VoucherDetailDto
            {
                VoucherId = voucher.Id,
                VoucherNo = voucher.VoucherNo,
                VoucherTypeId = voucher.VoucherTypeId,
                VoucherType = voucher.VoucherType?.VoucherTypeName,
                VoucherDate = voucher.VoucherDate,
                BranchId = voucher.BranchId,
                Description = voucher.Description,
                Entries = voucher.Entries.Select(e => new VoucherEntryInfo
                {
                    VoucherEntryId = e.Id,
                    LedgerId = e.LedgerId,
                    SubLedgerId = e.SubLedgerId,
                    EntryType = e.EntryType,
                    Amount = e.Amount,
                    Narration = e.Description
                }).ToList(),
                TotalDebit = voucher.TotalDebit,
                TotalCredit = voucher.TotalCredit,
                Status = voucher.Status
            };
        }

        #endregion

        #region Ledger Management

        public async Task<PaginatedResponse<LedgerDto>> GetLedgersAsync(int page, int pageSize, int? ledgerGroupId = null, string ledgerType = null, CancellationToken cancellationToken = default)
        {
            var query = _context.Ledgers
                .Include(l => l.LedgerGroup)
                .AsQueryable();

            if (ledgerGroupId.HasValue)
                query = query.Where(l => l.LedgerGroupId == ledgerGroupId.Value);

            if (!string.IsNullOrEmpty(ledgerType))
                query = query.Where(l => l.LedgerGroup != null && l.LedgerGroup.LedgerGroupName == ledgerType);

            var totalRecords = await query.CountAsync(cancellationToken);
            var ledgers = await query
                .OrderBy(l => l.LedgerCode)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            var ledgerDtos = ledgers.Select(l => new LedgerDto
            {
                LedgerId = l.Id,
                LedgerCode = l.LedgerCode,
                LedgerName = l.LedgerName,
                LedgerGroup = l.LedgerGroup?.LedgerGroupName,
                OpeningBalance = l.OpeningBalance,
                CurrentBalance = l.CurrentBalance
            }).ToList();

            return new PaginatedResponse<LedgerDto>
            {
                Data = ledgerDtos,
                Pagination = new PaginationInfo
                {
                    Page = page,
                    PageSize = pageSize,
                    TotalRecords = totalRecords,
                    TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize)
                }
            };
        }

        public async Task<NovieTech.API.Core.DTOs.Accounting.LedgerBalanceDto> GetLedgerBalanceAsync(int ledgerId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default)
        {
            var ledger = await _ledgerRepository.GetByIdAsync(ledgerId, cancellationToken);
            if (ledger == null)
                throw new KeyNotFoundException($"Ledger with ID {ledgerId} not found");

            var voucherEntries = await _context.VoucherEntries
                .Where(ve => ve.LedgerId == ledgerId && ve.Voucher.VoucherDate >= fromDate && ve.Voucher.VoucherDate <= toDate)
                .Include(ve => ve.Voucher)
                .ToListAsync(cancellationToken);

            var totalDebit = voucherEntries.Where(ve => ve.EntryType == "Debit").Sum(ve => ve.Amount);
            var totalCredit = voucherEntries.Where(ve => ve.EntryType == "Credit").Sum(ve => ve.Amount);
            var closingBalance = ledger.OpeningBalance + totalDebit - totalCredit;

            return new NovieTech.API.Core.DTOs.Accounting.LedgerBalanceDto
            {
                LedgerId = ledger.Id,
                LedgerName = ledger.LedgerName,
                OpeningBalance = ledger.OpeningBalance,
                TotalDebit = totalDebit,
                TotalCredit = totalCredit,
                ClosingBalance = closingBalance
            };
        }

        #endregion

        #region Reports

        public async Task<NovieTech.API.Core.DTOs.Accounting.TrialBalanceDto> GenerateTrialBalanceAsync(DateTime asOfDate, int? branchId = null, CancellationToken cancellationToken = default)
        {
            var ledgers = await _context.Ledgers
                .Include(l => l.VoucherEntries)
                .ToListAsync(cancellationToken);

            var trialBalanceLineItems = new List<TrialBalanceLineDto>();
            decimal totalDebit = 0;
            decimal totalCredit = 0;

            foreach (var ledger in ledgers)
            {
                var debitEntries = ledger.VoucherEntries.Where(ve => ve.EntryType == "Debit" && ve.Voucher.VoucherDate <= asOfDate).Sum(ve => ve.Amount);
                var creditEntries = ledger.VoucherEntries.Where(ve => ve.EntryType == "Credit" && ve.Voucher.VoucherDate <= asOfDate).Sum(ve => ve.Amount);

                var debitAmount = ledger.OpeningBalance + debitEntries;
                var creditAmount = creditEntries;

                if (debitAmount != 0 || creditAmount != 0)
                {
                    trialBalanceLineItems.Add(new TrialBalanceLineDto
                    {
                        LedgerId = ledger.Id,
                        LedgerName = ledger.LedgerName,
                        LedgerGroup = ledger.LedgerGroup?.LedgerGroupName,
                        Debit = debitAmount > 0 ? debitAmount : 0,
                        Credit = creditAmount > 0 ? creditAmount : 0
                    });

                    totalDebit += debitAmount > 0 ? debitAmount : 0;
                    totalCredit += creditAmount > 0 ? creditAmount : 0;
                }
            }

            return new NovieTech.API.Core.DTOs.Accounting.TrialBalanceDto
            {
                AsOfDate = asOfDate,
                Ledgers = trialBalanceLineItems,
                TotalDebit = totalDebit,
                TotalCredit = totalCredit,
                IsBalanced = totalDebit == totalCredit
            };
        }

        #endregion
    }
}
