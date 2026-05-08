using NovieTech.API.Core.DTOs.Common;
using NovieTech.API.Core.DTOs.Sales;

namespace NovieTech.API.Core.Interfaces
{
    public interface ISalesService
    {
        // Sales Order Management
        Task<SalesOrderDto> CreateSalesOrderAsync(CreateSalesOrderRequest request, CancellationToken cancellationToken = default);
        Task<PaginatedResponse<SalesOrderDto>> GetSalesOrdersAsync(int page, int pageSize, int? branchId = null, int? customerId = null, string status = null, CancellationToken cancellationToken = default);
        Task<SalesOrderDetailDto> GetSalesOrderByIdAsync(int salesOrderId, CancellationToken cancellationToken = default);

        // Invoice Management
        Task<InvoiceDto> CreateInvoiceAsync(CreateInvoiceRequest request, CancellationToken cancellationToken = default);
        Task<PaginatedResponse<InvoiceDto>> GetInvoicesAsync(int page, int pageSize, int? branchId = null, int? customerId = null, string paymentStatus = null, DateTime? fromDate = null, DateTime? toDate = null, CancellationToken cancellationToken = default);
        Task<InvoiceDetailDto> GetInvoiceByIdAsync(int invoiceId, CancellationToken cancellationToken = default);

        // Payment Management
        Task<PaymentDto> CreatePaymentAsync(CreatePaymentRequest request, CancellationToken cancellationToken = default);
        Task<PaginatedResponse<PaymentDto>> GetPaymentsAsync(int page, int pageSize, int? invoiceId = null, CancellationToken cancellationToken = default);
        Task<PaymentDto> GetPaymentByIdAsync(int paymentId, CancellationToken cancellationToken = default);

        // Collection Management
        Task<CollectionDto> CreateCollectionAsync(CreateCollectionRequest request, CancellationToken cancellationToken = default);
        Task<PaginatedResponse<CollectionDto>> GetCollectionsAsync(int page, int pageSize, int? customerId = null, CancellationToken cancellationToken = default);

        // Reports
        Task<SalesReportDto> GenerateSalesReportAsync(GenerateSalesReportRequest request, CancellationToken cancellationToken = default);
    }

    public class SalesOrderDetailDto
    {
        public int SalesOrderId { get; set; }
        public string SalesOrderNo { get; set; }
        public DateTime OrderDate { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public int BranchId { get; set; }
        public int SalesUserId { get; set; }
        public List<SalesOrderItemInfo> Items { get; set; } = new List<SalesOrderItemInfo>();
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }
    }

    public class SalesOrderItemInfo
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Discount { get; set; }
        public decimal LineTotal { get; set; }
    }

    public class InvoiceDetailDto
    {
        public int InvoiceId { get; set; }
        public string InvoiceNo { get; set; }
        public DateTime InvoiceDate { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public List<InvoiceItemInfo> Items { get; set; } = new List<InvoiceItemInfo>();
        public decimal TotalAmount { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal NetAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal OutstandingAmount { get; set; }
        public string PaymentStatus { get; set; }
    }

    public class InvoiceItemInfo
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Discount { get; set; }
        public decimal LineTotal { get; set; }
    }

    public class GenerateSalesReportRequest
    {
        public string ReportType { get; set; } // DailySalesReport, MonthlySalesReport, SalesAnalysis, TopProducts, CustomerWiseSales
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public int? BranchId { get; set; }
        public string Format { get; set; } = "json"; // json, excel, pdf
    }

    public class SalesReportDto
    {
        public string ReportType { get; set; }
        public DateTime GeneratedAt { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public decimal TotalSales { get; set; }
        public int TotalInvoices { get; set; }
        public decimal TotalCollections { get; set; }
        public List<ReportItemInfo> Items { get; set; } = new List<ReportItemInfo>();
    }

    public class ReportItemInfo
    {
        public string ItemName { get; set; }
        public decimal Amount { get; set; }
        public int Quantity { get; set; }
    }
}
