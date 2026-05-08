namespace NovieTech.API.Core.DTOs.Sales
{
    public class SalesOrderDto
    {
        public int SalesOrderId { get; set; }
        public string SalesOrderNo { get; set; }
        public int CustomerId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal NetAmount { get; set; }
        public string Status { get; set; }
        public List<SalesOrderItemDto> Items { get; set; } = new List<SalesOrderItemDto>();
    }

    public class SalesOrderItemDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Discount { get; set; }
        public decimal Amount { get; set; }
    }

    public class CreateSalesOrderRequest
    {
        public int CustomerId { get; set; }
        public int BranchId { get; set; }
        public int SalesUserId { get; set; }
        public List<SalesOrderItemRequest> Items { get; set; } = new List<SalesOrderItemRequest>();
        public string Notes { get; set; }
    }

    public class SalesOrderItemRequest
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Discount { get; set; }
    }
}
