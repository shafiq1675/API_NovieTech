namespace NovieTech.API.Core.DTOs.Inventory
{
    public class ProductDto
    {
        public int ProductId { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public int? BrandId { get; set; }
        public string BrandName { get; set; }
        public decimal SellingPrice { get; set; }
        public decimal CostPrice { get; set; }
        public string BarCode { get; set; }
        public StockDto Stock { get; set; }
        public int ReorderLevel { get; set; }
        public string Status { get; set; }
    }

    public class StockDto
    {
        public int CurrentQuantity { get; set; }
        public int ReservedQuantity { get; set; }
        public int AvailableQuantity { get; set; }
    }

    public class CreateProductRequest
    {
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public int BrandId { get; set; }
        public int CategoryId { get; set; }
        public int? SubCategoryId { get; set; }
        public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }
        public int ReorderLevel { get; set; }
        public int ReorderQuantity { get; set; }
        public string Specifications { get; set; }
    }

    public class UpdateProductRequest
    {
        public string ProductName { get; set; }
        public decimal SellingPrice { get; set; }
        public decimal CostPrice { get; set; }
        public int ReorderLevel { get; set; }        public string Status { get; set; }    }
}
