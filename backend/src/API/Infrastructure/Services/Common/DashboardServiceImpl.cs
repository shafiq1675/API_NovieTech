using Microsoft.EntityFrameworkCore;
using NovieTech.API.Core.Interfaces;
using NovieTech.API.Infrastructure.Data;

namespace NovieTech.API.Infrastructure.Services.Common
{
    public class DashboardServiceImpl : IDashboardService
    {
        private readonly AppDbContext _context;

        public DashboardServiceImpl(AppDbContext context)
        {
            _context = context;
        }

        public async Task<SalesKPIDto> GetSalesKPIAsync(string period, int? branchId = null, CancellationToken cancellationToken = default)
        {
            var dateFrom = GetDateRange(period).from;
            var dateTo = GetDateRange(period).to;

            var invoices = await _context.Invoices
                .Where(i => i.InvoiceDate >= dateFrom && i.InvoiceDate <= dateTo)
                .ToListAsync(cancellationToken);

            var totalSales = invoices.Sum(i => i.TotalAmount);
            var totalCollections = invoices.Sum(i => i.PaidAmount);
            var pendingCollections = invoices.Sum(i => i.OutstandingAmount);

            var customers = await _context.Customers.CountAsync(cancellationToken);

            return new SalesKPIDto
            {
                TotalSales = totalSales,
                TotalInvoices = invoices.Count,
                PendingCollections = pendingCollections,
                TotalCustomers = customers,
                TopProducts = new List<TopProductInfo>()
            };
        }

        public async Task<InventoryStatusDto> GetInventoryStatusAsync(int? branchId = null, CancellationToken cancellationToken = default)
        {
            var stocks = await _context.Stock
                .Include(s => s.Product)
                .ToListAsync(cancellationToken);

            if (branchId.HasValue)
                stocks = stocks.Where(s => s.BranchId == branchId.Value).ToList();

            var criticalItems = stocks
                .Where(s => s.CurrentQuantity <= s.Product.ReorderLevel)
                .Select(s => new CriticalItemInfo
                {
                    ProductId = s.ProductId,
                    ProductName = s.Product.ProductName,
                    CurrentStock = s.CurrentQuantity,
                    ReorderLevel = s.Product.ReorderLevel,
                    Status = s.CurrentQuantity == 0 ? "OutOfStock" : s.CurrentQuantity < s.Product.ReorderLevel ? "LowStock" : "Normal"
                }).ToList();

            return new InventoryStatusDto
            {
                BranchStock = new BranchInventoryStatus
                {
                    TotalItems = stocks.Count,
                    LowStockItems = stocks.Count(s => s.CurrentQuantity <= s.Product.ReorderLevel && s.CurrentQuantity > 0),
                    OutOfStockItems = stocks.Count(s => s.CurrentQuantity == 0)
                },
                DepotStock = new DepotInventoryStatus
                {
                    TotalItems = stocks.Sum(s => s.CurrentQuantity),
                    ReservedItems = stocks.Sum(s => s.ReservedQuantity),
                    AvailableItems = stocks.Sum(s => s.CurrentQuantity - s.ReservedQuantity)
                },
                NationalStock = new NationalInventoryStatus
                {
                    TotalItems = stocks.Sum(s => s.CurrentQuantity),
                    ReservedItems = stocks.Sum(s => s.ReservedQuantity),
                    AvailableItems = stocks.Sum(s => s.CurrentQuantity - s.ReservedQuantity)
                },
                CriticalItems = criticalItems
            };
        }

        private (DateTime from, DateTime to) GetDateRange(string period)
        {
            var today = DateTime.UtcNow;
            return period.ToLower() switch
            {
                "today" => (today.Date, today),
                "week" => (today.AddDays(-7), today),
                "month" => (today.AddMonths(-1), today),
                "quarter" => (today.AddMonths(-3), today),
                "year" => (today.AddYears(-1), today),
                _ => (today.AddDays(-7), today)
            };
        }
    }
}
