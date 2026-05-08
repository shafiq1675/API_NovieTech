namespace NovieTech.API.Core.DTOs.Inventory
{
    public class StockBranchSummaryDto
    {
        public int BranchId { get; set; }
        public string BranchName { get; set; }
        public int TotalSKUs { get; set; }
        public int LowStockItems { get; set; }
        public int OutOfStockItems { get; set; }
        public decimal TotalStockValue { get; set; }
        public List<StockItemDto> StockItems { get; set; } = new List<StockItemDto>();
    }

    public class StockItemDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal Value { get; set; }
    }

    public class StockTransferRequest
    {
        public int ProductId { get; set; }
        public int FromBranchId { get; set; }
        public int ToBranchId { get; set; }
        public int Quantity { get; set; }
        public string Reason { get; set; }
    }

    public class StockTransferResponse
    {
        public int TransactionId { get; set; }
        public int ProductId { get; set; }
        public string TransactionType { get; set; }
        public int Quantity { get; set; }
        public DateTime TransactionDate { get; set; }
        public string Status { get; set; }
    }

    public class TransferStockRequest : StockTransferRequest
    {
    }
}
