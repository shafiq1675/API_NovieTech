using NovieTech.API.Core.DTOs.Common;
using NovieTech.API.Core.DTOs.Inventory;

namespace NovieTech.API.Core.Interfaces
{
    public interface IInventoryService
    {
        // Product Management
        Task<PaginatedResponse<ProductDto>> GetProductsAsync(int page, int pageSize, int? categoryId = null, int? brandId = null, string searchTerm = null, CancellationToken cancellationToken = default);
        Task<ProductDetailDto> GetProductByIdAsync(int productId, CancellationToken cancellationToken = default);
        Task<ProductDto> CreateProductAsync(CreateProductRequest request, CancellationToken cancellationToken = default);
        Task<ProductDto> UpdateProductAsync(int productId, UpdateProductRequest request, CancellationToken cancellationToken = default);

        // Stock Management
        Task<BranchStockDto> GetBranchStockAsync(int branchId, CancellationToken cancellationToken = default);
        Task<DepotStockDto> GetDepotStockAsync(int depotId, CancellationToken cancellationToken = default);
        Task<NationalStockDto> GetNationalStockAsync(CancellationToken cancellationToken = default);
        Task<StockTransferResponse> TransferStockAsync(TransferStockRequest request, CancellationToken cancellationToken = default);

        // Category Management
        Task<List<CategoryDto>> GetCategoriesAsync(CancellationToken cancellationToken = default);
        Task<CategoryDto> CreateCategoryAsync(CreateCategoryRequest request, CancellationToken cancellationToken = default);

        // Reports
        Task<StockReportDto> GenerateStockReportAsync(GenerateStockReportRequest request, CancellationToken cancellationToken = default);
    }

    public class ProductDetailDto
    {
        public int ProductId { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string BrandName { get; set; }
        public string CategoryName { get; set; }
        public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }
        public string BarCode { get; set; }
        public List<SpecificationInfo> Specifications { get; set; } = new List<SpecificationInfo>();
        public BranchStockInfo BranchStock { get; set; }
        public DepotStockInfo DepotStock { get; set; }
        public NationalStockInfo NationalStock { get; set; }
        public int ReorderLevel { get; set; }
        public string Status { get; set; }
    }

    public class SpecificationInfo
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }

    public class BranchStockInfo
    {
        public int CurrentQuantity { get; set; }
        public int ReservedQuantity { get; set; }
        public int AvailableQuantity { get; set; }
    }

    public class DepotStockInfo
    {
        public int DepotQuantity { get; set; }
        public int AvailableQuantity { get; set; }
    }

    public class NationalStockInfo
    {
        public int TotalQuantity { get; set; }
        public int AvailableQuantity { get; set; }
    }

    public class BranchStockDto
    {
        public int BranchId { get; set; }
        public string BranchName { get; set; }
        public int TotalSKUs { get; set; }
        public int LowStockItems { get; set; }
        public int OutOfStockItems { get; set; }
        public decimal TotalStockValue { get; set; }
        public List<StockItemInfo> Stock { get; set; } = new List<StockItemInfo>();
    }

    public class DepotStockDto
    {
        public int DepotId { get; set; }
        public string DepotName { get; set; }
        public int TotalQuantity { get; set; }
        public int ReservedQuantity { get; set; }
        public int AvailableQuantity { get; set; }
        public List<TopMovingProductInfo> TopMovingProducts { get; set; } = new List<TopMovingProductInfo>();
    }

    public class NationalStockDto
    {
        public int TotalQuantity { get; set; }
        public int ReservedQuantity { get; set; }
        public int AvailableQuantity { get; set; }
        public List<DepotSummary> ByDepot { get; set; } = new List<DepotSummary>();
    }

    public class StockItemInfo
    {
        public int ProductId { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public int ReservedQuantity { get; set; }
        public int AvailableQuantity { get; set; }
    }

    public class TopMovingProductInfo
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int SalesCount { get; set; }
    }

    public class DepotSummary
    {
        public string DepotName { get; set; }
        public int Quantity { get; set; }
    }

    public class CreateCategoryRequest
    {
        public string CategoryName { get; set; }
        public string Description { get; set; }
    }

    public class CategoryDto
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string Description { get; set; }
    }

    public class GenerateStockReportRequest
    {
        public string ReportType { get; set; } // DetailedStock, LowStock, OutOfStock, MovementAnalysis
        public int? BranchId { get; set; }
        public int? DepotId { get; set; }
        public string Format { get; set; } = "json"; // json, excel, pdf
    }

    public class StockReportDto
    {
        public string ReportType { get; set; }
        public DateTime GeneratedAt { get; set; }
        public List<StockReportItem> Items { get; set; } = new List<StockReportItem>();
    }

    public class StockReportItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int CurrentStock { get; set; }
        public int ReorderLevel { get; set; }
        public decimal Value { get; set; }
    }
}
