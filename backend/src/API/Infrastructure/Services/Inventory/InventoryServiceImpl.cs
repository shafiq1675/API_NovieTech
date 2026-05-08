using Microsoft.EntityFrameworkCore;
using NovieTech.API.Core.DTOs.Common;
using NovieTech.API.Core.DTOs.Inventory;
using NovieTech.API.Core.Interfaces;
using NovieTech.API.Infrastructure.Data;
using NovieTech.API.Infrastructure.Models.Inventory;

namespace NovieTech.API.Infrastructure.Services.Inventory
{
    public class InventoryServiceImpl : IInventoryService
    {
        private readonly AppDbContext _context;
        private readonly IRepository<Product> _productRepository;
        private readonly IRepository<Stock> _stockRepository;
        private readonly IRepository<Category> _categoryRepository;

        public InventoryServiceImpl(AppDbContext context, IRepository<Product> productRepository, 
            IRepository<Stock> stockRepository, IRepository<Category> categoryRepository)
        {
            _context = context;
            _productRepository = productRepository;
            _stockRepository = stockRepository;
            _categoryRepository = categoryRepository;
        }

        #region Product Management

        public async Task<PaginatedResponse<ProductDto>> GetProductsAsync(int page, int pageSize, int? categoryId = null, int? brandId = null, string searchTerm = null, CancellationToken cancellationToken = default)
        {
            var query = _context.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .AsQueryable();

            if (categoryId.HasValue)
                query = query.Where(p => p.CategoryId == categoryId.Value);

            if (brandId.HasValue)
                query = query.Where(p => p.BrandId == brandId.Value);

            if (!string.IsNullOrEmpty(searchTerm))
                query = query.Where(p => p.ProductName.Contains(searchTerm) || p.ProductCode.Contains(searchTerm));

            var totalRecords = await query.CountAsync(cancellationToken);
            var products = await query
                .OrderBy(p => p.ProductCode)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            var productDtos = products.Select(p => new ProductDto
            {
                ProductId = p.Id,
                ProductCode = p.ProductCode,
                ProductName = p.ProductName,
                BrandName = p.Brand?.BrandName,
                CategoryName = p.Category?.CategoryName,
                SellingPrice = p.SellingPrice,
                CostPrice = p.CostPrice,
                BarCode = p.BarCode,
                ReorderLevel = p.ReorderLevel,
                Status = p.Status
            }).ToList();

            return new PaginatedResponse<ProductDto>
            {
                Data = productDtos,
                Pagination = new PaginationInfo
                {
                    Page = page,
                    PageSize = pageSize,
                    TotalRecords = totalRecords,
                    TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize)
                }
            };
        }

        public async Task<ProductDetailDto> GetProductByIdAsync(int productId, CancellationToken cancellationToken = default)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .FirstOrDefaultAsync(p => p.Id == productId, cancellationToken);

            if (product == null)
                throw new KeyNotFoundException($"Product with ID {productId} not found");

            return new ProductDetailDto
            {
                ProductId = product.Id,
                ProductCode = product.ProductCode,
                ProductName = product.ProductName,
                BrandName = product.Brand?.BrandName,
                CategoryName = product.Category?.CategoryName,
                CostPrice = product.CostPrice,
                SellingPrice = product.SellingPrice,
                BarCode = product.BarCode,
                ReorderLevel = product.ReorderLevel,
                Status = product.Status,
                Specifications = new List<SpecificationInfo>() // Map from specs table if exists
            };
        }

        public async Task<ProductDto> CreateProductAsync(NovieTech.API.Core.DTOs.Inventory.CreateProductRequest request, CancellationToken cancellationToken = default)
        {
            var product = new Product
            {
                ProductCode = request.ProductCode,
                ProductName = request.ProductName,
                BrandId = request.BrandId,
                CategoryId = request.CategoryId,
                CostPrice = request.CostPrice,
                SellingPrice = request.SellingPrice,
                ReorderLevel = request.ReorderLevel,
                ReorderQuantity = request.ReorderQuantity,
                BarCode = Guid.NewGuid().ToString(),
                Status = "Active",
                CreatedAt = DateTime.UtcNow
            };

            await _productRepository.AddAsync(product, cancellationToken);
            await _productRepository.SaveAsync(cancellationToken);

            return new ProductDto
            {
                ProductId = product.Id,
                ProductCode = product.ProductCode,
                ProductName = product.ProductName,
                SellingPrice = product.SellingPrice,
                CostPrice = product.CostPrice,
                BarCode = product.BarCode,
                ReorderLevel = product.ReorderLevel,
                Status = product.Status
            };
        }

        public async Task<ProductDto> UpdateProductAsync(int productId, NovieTech.API.Core.DTOs.Inventory.UpdateProductRequest request, CancellationToken cancellationToken = default)
        {
            var product = await _productRepository.GetByIdAsync(productId, cancellationToken);
            if (product == null)
                throw new KeyNotFoundException($"Product with ID {productId} not found");

            product.ProductName = request.ProductName ?? product.ProductName;
            product.CostPrice = request.CostPrice > 0 ? request.CostPrice : product.CostPrice;
            product.SellingPrice = request.SellingPrice > 0 ? request.SellingPrice : product.SellingPrice;
            product.ReorderLevel = request.ReorderLevel > 0 ? request.ReorderLevel : product.ReorderLevel;
            product.Status = request.Status ?? product.Status;
            product.UpdatedAt = DateTime.UtcNow;

            _productRepository.Update(product);
            await _productRepository.SaveAsync(cancellationToken);

            return new ProductDto
            {
                ProductId = product.Id,
                ProductCode = product.ProductCode,
                ProductName = product.ProductName,
                SellingPrice = product.SellingPrice,
                CostPrice = product.CostPrice,
                BarCode = product.BarCode,
                ReorderLevel = product.ReorderLevel,
                Status = product.Status
            };
        }

        #endregion

        #region Stock Management

        public async Task<BranchStockDto> GetBranchStockAsync(int branchId, CancellationToken cancellationToken = default)
        {
            var branch = await _context.Branches.FirstOrDefaultAsync(b => b.Id == branchId, cancellationToken);
            if (branch == null)
                throw new KeyNotFoundException($"Branch with ID {branchId} not found");

            var stocks = await _context.Stock
                .Include(s => s.Product)
                .Where(s => s.BranchId == branchId)
                .ToListAsync(cancellationToken);

            return new BranchStockDto
            {
                BranchId = branchId,
                BranchName = branch.BranchName,
                TotalSKUs = stocks.Count,
                LowStockItems = stocks.Count(s => s.CurrentQuantity <= s.Product.ReorderLevel),
                OutOfStockItems = stocks.Count(s => s.CurrentQuantity == 0),
                TotalStockValue = stocks.Sum(s => s.CurrentQuantity * s.Product.CostPrice),
                Stock = stocks.Select(s => new StockItemInfo
                {
                    ProductId = s.ProductId,
                    ProductCode = s.Product.ProductCode,
                    ProductName = s.Product.ProductName,
                    Quantity = s.CurrentQuantity,
                    ReservedQuantity = s.ReservedQuantity,
                    AvailableQuantity = s.CurrentQuantity - s.ReservedQuantity
                }).ToList()
            };
        }

        public async Task<DepotStockDto> GetDepotStockAsync(int depotId, CancellationToken cancellationToken = default)
        {
            // Mock depot stock - would need Depot entity in real scenario
            return new DepotStockDto
            {
                DepotId = depotId,
                DepotName = $"Depot {depotId}",
                TotalQuantity = 10000,
                ReservedQuantity = 500,
                AvailableQuantity = 9500,
                TopMovingProducts = new List<TopMovingProductInfo>()
            };
        }

        public async Task<NationalStockDto> GetNationalStockAsync(CancellationToken cancellationToken = default)
        {
            var allStocks = await _context.Stock.ToListAsync(cancellationToken);
            var totalQty = allStocks.Sum(s => s.CurrentQuantity);
            var reservedQty = allStocks.Sum(s => s.ReservedQuantity);

            return new NationalStockDto
            {
                TotalQuantity = totalQty,
                ReservedQuantity = reservedQty,
                AvailableQuantity = totalQty - reservedQty,
                ByDepot = new List<DepotSummary>()
            };
        }

        public async Task<NovieTech.API.Core.DTOs.Inventory.StockTransferResponse> TransferStockAsync(NovieTech.API.Core.DTOs.Inventory.TransferStockRequest request, CancellationToken cancellationToken = default)
        {
            var fromStock = await _context.Stock
                .FirstOrDefaultAsync(s => s.ProductId == request.ProductId && s.BranchId == request.FromBranchId, cancellationToken);

            if (fromStock == null || fromStock.CurrentQuantity < request.Quantity)
                throw new InvalidOperationException("Insufficient stock for transfer");

            fromStock.CurrentQuantity -= request.Quantity;
            _context.Stock.Update(fromStock);

            var toStock = await _context.Stock
                .FirstOrDefaultAsync(s => s.ProductId == request.ProductId && s.BranchId == request.ToBranchId, cancellationToken);

            if (toStock == null)
            {
                toStock = new Stock
                {
                    ProductId = request.ProductId,
                    BranchId = request.ToBranchId,
                    CurrentQuantity = request.Quantity,
                    ReservedQuantity = 0,
                    CreatedAt = DateTime.UtcNow
                };
                _context.Stock.Add(toStock);
            }
            else
            {
                toStock.CurrentQuantity += request.Quantity;
                _context.Stock.Update(toStock);
            }

            await _context.SaveChangesAsync(cancellationToken);

            return new StockTransferResponse
            {
                TransactionId = 1, // Mock ID
                ProductId = request.ProductId,
                TransactionType = "Transfer",
                Quantity = request.Quantity,
                TransactionDate = DateTime.UtcNow,
                Status = "Completed"
            };
        }

        #endregion

        #region Category Management

        public async Task<List<CategoryDto>> GetCategoriesAsync(CancellationToken cancellationToken = default)
        {
            var categories = await _context.Categories
                .ToListAsync(cancellationToken);

            return categories.Select(c => new CategoryDto
            {
                CategoryId = c.Id,
                CategoryName = c.CategoryName,
                Description = c.Description
            }).ToList();
        }

        public async Task<CategoryDto> CreateCategoryAsync(CreateCategoryRequest request, CancellationToken cancellationToken = default)
        {
            var category = new Category
            {
                CategoryName = request.CategoryName,
                Description = request.Description,
                CreatedAt = DateTime.UtcNow
            };

            await _categoryRepository.AddAsync(category, cancellationToken);
            await _categoryRepository.SaveAsync(cancellationToken);

            return new CategoryDto
            {
                CategoryId = category.Id,
                CategoryName = category.CategoryName,
                Description = category.Description
            };
        }

        #endregion

        #region Reports

        public async Task<StockReportDto> GenerateStockReportAsync(GenerateStockReportRequest request, CancellationToken cancellationToken = default)
        {
            var products = await _context.Products
                .Include(p => p.Stock)
                .ToListAsync(cancellationToken);

            List<StockReportItem> items = new();

            switch (request.ReportType)
            {
                case "LowStock":
                    items = products
                        .Where(p => p.Stock.Any(s => s.CurrentQuantity <= p.ReorderLevel))
                        .Select(p => new StockReportItem
                        {
                            ProductId = p.Id,
                            ProductName = p.ProductName,
                            CurrentStock = p.Stock.Sum(s => s.CurrentQuantity),
                            ReorderLevel = p.ReorderLevel,
                            Value = p.Stock.Sum(s => s.CurrentQuantity) * p.CostPrice
                        }).ToList();
                    break;

                case "OutOfStock":
                    items = products
                        .Where(p => p.Stock.Sum(s => s.CurrentQuantity) == 0)
                        .Select(p => new StockReportItem
                        {
                            ProductId = p.Id,
                            ProductName = p.ProductName,
                            CurrentStock = 0,
                            ReorderLevel = p.ReorderLevel,
                            Value = 0
                        }).ToList();
                    break;

                default: // DetailedStock
                    items = products
                        .Select(p => new StockReportItem
                        {
                            ProductId = p.Id,
                            ProductName = p.ProductName,
                            CurrentStock = p.Stock.Sum(s => s.CurrentQuantity),
                            ReorderLevel = p.ReorderLevel,
                            Value = p.Stock.Sum(s => s.CurrentQuantity) * p.CostPrice
                        }).ToList();
                    break;
            }

            return new StockReportDto
            {
                ReportType = request.ReportType,
                GeneratedAt = DateTime.UtcNow,
                Items = items
            };
        }

        #endregion
    }
}
