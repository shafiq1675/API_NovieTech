namespace NovieTech.API.Core.Interfaces
{
    public interface IDashboardService
    {
        Task<SalesKPIDto> GetSalesKPIAsync(string period, int? branchId = null, CancellationToken cancellationToken = default);
        Task<InventoryStatusDto> GetInventoryStatusAsync(int? branchId = null, CancellationToken cancellationToken = default);
    }

    public class SalesKPIDto
    {
        public decimal TotalSales { get; set; }
        public int TotalInvoices { get; set; }
        public decimal PendingCollections { get; set; }
        public int TotalCustomers { get; set; }
        public List<TopProductInfo> TopProducts { get; set; } = new List<TopProductInfo>();
    }

    public class TopProductInfo
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int SalesCount { get; set; }
        public decimal TotalAmount { get; set; }
    }

    public class InventoryStatusDto
    {
        public BranchInventoryStatus BranchStock { get; set; }
        public DepotInventoryStatus DepotStock { get; set; }
        public NationalInventoryStatus NationalStock { get; set; }
        public List<CriticalItemInfo> CriticalItems { get; set; } = new List<CriticalItemInfo>();
    }

    public class BranchInventoryStatus
    {
        public int TotalItems { get; set; }
        public int LowStockItems { get; set; }
        public int OutOfStockItems { get; set; }
    }

    public class DepotInventoryStatus
    {
        public int TotalItems { get; set; }
        public int ReservedItems { get; set; }
        public int AvailableItems { get; set; }
    }

    public class NationalInventoryStatus
    {
        public int TotalItems { get; set; }
        public int ReservedItems { get; set; }
        public int AvailableItems { get; set; }
    }

    public class CriticalItemInfo
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int CurrentStock { get; set; }
        public int ReorderLevel { get; set; }
        public string Status { get; set; } // LowStock, OutOfStock, Critical
    }
}
