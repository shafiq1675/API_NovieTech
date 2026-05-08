using Microsoft.EntityFrameworkCore;
using NovieTech.API.Core.DTOs.Common;
using NovieTech.API.Core.DTOs.Sales;
using NovieTech.API.Core.Interfaces;
using NovieTech.API.Infrastructure.Data;
using NovieTech.API.Infrastructure.Models.Sales;

namespace NovieTech.API.Infrastructure.Services.Sales
{
    public class SalesServiceImpl : ISalesService
    {
        private readonly AppDbContext _context;
        private readonly IRepository<SalesOrder> _salesOrderRepository;
        private readonly IRepository<Invoice> _invoiceRepository;
        private readonly IRepository<Payment> _paymentRepository;
        private readonly IRepository<Collection> _collectionRepository;

        public SalesServiceImpl(AppDbContext context, IRepository<SalesOrder> salesOrderRepository,
            IRepository<Invoice> invoiceRepository, IRepository<Payment> paymentRepository,
            IRepository<Collection> collectionRepository)
        {
            _context = context;
            _salesOrderRepository = salesOrderRepository;
            _invoiceRepository = invoiceRepository;
            _paymentRepository = paymentRepository;
            _collectionRepository = collectionRepository;
        }

        #region Sales Order Management

        public async Task<SalesOrderDto> CreateSalesOrderAsync(NovieTech.API.Core.DTOs.Sales.CreateSalesOrderRequest request, CancellationToken cancellationToken = default)
        {
            var salesOrder = new SalesOrder
            {
                CustomerId = request.CustomerId,
                BranchId = request.BranchId,
                SalesUserId = request.SalesUserId,
                OrderDate = DateTime.UtcNow,
                SalesOrderNo = $"SO-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().GetHashCode() % 1000:000}",
                Notes = request.Notes,
                Status = "Pending",
                CreatedAt = DateTime.UtcNow
            };

            var totalAmount = 0m;
            foreach (var item in request.Items)
            {
                var lineTotal = (item.Quantity * item.UnitPrice) - item.Discount;
                totalAmount += lineTotal;

                var orderItem = new SalesOrderItem
                {
                    SalesOrderId = salesOrder.Id,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    Discount = item.Discount,
                    Amount = lineTotal
                };
                salesOrder.Items.Add(orderItem);
            }

            salesOrder.TotalAmount = totalAmount;
            await _salesOrderRepository.AddAsync(salesOrder, cancellationToken);
            await _salesOrderRepository.SaveAsync(cancellationToken);

            return new SalesOrderDto
            {
                SalesOrderId = salesOrder.Id,
                SalesOrderNo = salesOrder.SalesOrderNo,
                OrderDate = salesOrder.OrderDate,
                CustomerId = salesOrder.CustomerId,
                TotalAmount = salesOrder.TotalAmount,
                Status = salesOrder.Status
            };
        }

        public async Task<PaginatedResponse<SalesOrderDto>> GetSalesOrdersAsync(int page, int pageSize, int? branchId = null, int? customerId = null, string status = null, CancellationToken cancellationToken = default)
        {
            var query = _context.SalesOrders.AsQueryable();

            if (branchId.HasValue)
                query = query.Where(so => so.BranchId == branchId.Value);

            if (customerId.HasValue)
                query = query.Where(so => so.CustomerId == customerId.Value);

            if (!string.IsNullOrEmpty(status))
                query = query.Where(so => so.Status == status);

            var totalRecords = await query.CountAsync(cancellationToken);
            var salesOrders = await query
                .OrderByDescending(so => so.OrderDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            var salesOrderDtos = salesOrders.Select(so => new SalesOrderDto
            {
                SalesOrderId = so.Id,
                SalesOrderNo = so.SalesOrderNo,
                OrderDate = so.OrderDate,
                CustomerId = so.CustomerId,
                TotalAmount = so.TotalAmount,
                Status = so.Status
            }).ToList();

            return new PaginatedResponse<SalesOrderDto>
            {
                Data = salesOrderDtos,
                Pagination = new PaginationInfo
                {
                    Page = page,
                    PageSize = pageSize,
                    TotalRecords = totalRecords,
                    TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize)
                }
            };
        }

        public async Task<SalesOrderDetailDto> GetSalesOrderByIdAsync(int salesOrderId, CancellationToken cancellationToken = default)
        {
            var salesOrder = await _context.SalesOrders
                .Include(so => so.Items)
                .Include(so => so.Customer)
                .FirstOrDefaultAsync(so => so.Id == salesOrderId, cancellationToken);

            if (salesOrder == null)
                throw new KeyNotFoundException($"Sales order with ID {salesOrderId} not found");

            return new SalesOrderDetailDto
            {
                SalesOrderId = salesOrder.Id,
                SalesOrderNo = salesOrder.SalesOrderNo,
                OrderDate = salesOrder.OrderDate,
                CustomerId = salesOrder.CustomerId,
                CustomerName = salesOrder.Customer?.CustomerName,
                BranchId = salesOrder.BranchId,
                SalesUserId = salesOrder.SalesUserId,
                Items = salesOrder.Items.Select(i => new SalesOrderItemInfo
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    Discount = i.Discount,
                    LineTotal = i.Amount
                }).ToList(),
                TotalAmount = salesOrder.TotalAmount,
                Status = salesOrder.Status
            };
        }

        #endregion

        #region Invoice Management

        public async Task<InvoiceDto> CreateInvoiceAsync(NovieTech.API.Core.DTOs.Sales.CreateInvoiceRequest request, CancellationToken cancellationToken = default)
        {
            var salesOrder = await _context.SalesOrders
                .Include(so => so.Items)
                .Include(so => so.Customer)
                .FirstOrDefaultAsync(so => so.Id == request.SalesOrderId, cancellationToken);

            if (salesOrder == null)
                throw new KeyNotFoundException("Sales order not found");

            var invoice = new Invoice
            {
                SalesOrderId = request.SalesOrderId,
                CustomerId = salesOrder.CustomerId,
                InvoiceDate = request.InvoiceDate,
                InvoiceNo = $"INV-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().GetHashCode() % 1000:000}",
                TotalAmount = salesOrder.TotalAmount,
                PaidAmount = 0,
                OutstandingAmount = salesOrder.TotalAmount,
                PaymentStatus = "Pending",
                Status = "Issued",
                BranchId = salesOrder.BranchId,
                CreatedAt = DateTime.UtcNow
            };

            await _invoiceRepository.AddAsync(invoice, cancellationToken);
            await _invoiceRepository.SaveAsync(cancellationToken);

            return new InvoiceDto
            {
                InvoiceId = invoice.Id,
                InvoiceNo = invoice.InvoiceNo,
                CustomerId = invoice.CustomerId,
                InvoiceDate = invoice.InvoiceDate,
                TotalAmount = invoice.TotalAmount,
                PaymentStatus = invoice.PaymentStatus
            };
        }

        public async Task<PaginatedResponse<InvoiceDto>> GetInvoicesAsync(int page, int pageSize, int? branchId = null, int? customerId = null, string paymentStatus = null, DateTime? fromDate = null, DateTime? toDate = null, CancellationToken cancellationToken = default)
        {
            var query = _context.Invoices.AsQueryable();

            if (customerId.HasValue)
                query = query.Where(i => i.CustomerId == customerId.Value);

            if (!string.IsNullOrEmpty(paymentStatus))
                query = query.Where(i => i.PaymentStatus == paymentStatus);

            if (fromDate.HasValue)
                query = query.Where(i => i.InvoiceDate >= fromDate.Value);

            if (toDate.HasValue)
                query = query.Where(i => i.InvoiceDate <= toDate.Value);

            var totalRecords = await query.CountAsync(cancellationToken);
            var invoices = await query
                .OrderByDescending(i => i.InvoiceDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Include(i => i.Customer)
                .ToListAsync(cancellationToken);

            var invoiceDtos = invoices.Select(i => new InvoiceDto
            {
                InvoiceId = i.Id,
                InvoiceNo = i.InvoiceNo,
                CustomerId = i.CustomerId,
                CustomerName = i.Customer?.CustomerName,
                InvoiceDate = i.InvoiceDate,
                TotalAmount = i.TotalAmount,
                PaidAmount = i.PaidAmount,
                OutstandingAmount = i.OutstandingAmount,
                PaymentStatus = i.PaymentStatus
            }).ToList();

            return new PaginatedResponse<InvoiceDto>
            {
                Data = invoiceDtos,
                Pagination = new PaginationInfo
                {
                    Page = page,
                    PageSize = pageSize,
                    TotalRecords = totalRecords,
                    TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize)
                }
            };
        }

        public async Task<InvoiceDetailDto> GetInvoiceByIdAsync(int invoiceId, CancellationToken cancellationToken = default)
        {
            var invoice = await _context.Invoices
                .Include(i => i.SalesOrder).ThenInclude(so => so.Items)
                .Include(i => i.Customer)
                .FirstOrDefaultAsync(i => i.Id == invoiceId, cancellationToken);

            if (invoice == null)
                throw new KeyNotFoundException($"Invoice with ID {invoiceId} not found");

            return new InvoiceDetailDto
            {
                InvoiceId = invoice.Id,
                InvoiceNo = invoice.InvoiceNo,
                InvoiceDate = invoice.InvoiceDate,
                CustomerId = invoice.CustomerId,
                CustomerName = invoice.Customer?.CustomerName,
                Items = invoice.SalesOrder.Items.Select(i => new InvoiceItemInfo
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    Discount = i.Discount,
                    LineTotal = i.Amount
                }).ToList(),
                TotalAmount = invoice.TotalAmount,
                PaidAmount = invoice.PaidAmount,
                OutstandingAmount = invoice.OutstandingAmount,
                PaymentStatus = invoice.PaymentStatus
            };
        }

        #endregion

        #region Payment Management

        public async Task<PaymentDto> CreatePaymentAsync(NovieTech.API.Core.DTOs.Sales.CreatePaymentRequest request, CancellationToken cancellationToken = default)
        {
            var invoice = await _invoiceRepository.GetByIdAsync(request.InvoiceId, cancellationToken);
            if (invoice == null)
                throw new KeyNotFoundException("Invoice not found");

            var payment = new Payment
            {
                InvoiceId = request.InvoiceId,
                CustomerId = invoice.CustomerId,
                PaymentMethod = request.PaymentMethod,
                PaymentAmount = request.PaymentAmount,
                PaymentDate = request.PaymentDate,
                PaymentNo = $"PAY-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().GetHashCode() % 1000:000}",
                ReferenceNumber = request.ReferenceNo,
                Status = "Completed",
                CreatedAt = DateTime.UtcNow
            };

            await _paymentRepository.AddAsync(payment, cancellationToken);
            await _paymentRepository.SaveAsync(cancellationToken);

            // Update invoice
            invoice.PaidAmount += request.PaymentAmount;
            invoice.OutstandingAmount = invoice.TotalAmount - invoice.PaidAmount;
            invoice.PaymentStatus = invoice.OutstandingAmount == 0 ? "Paid" : "PartiallyPaid";
            await _invoiceRepository.SaveAsync(cancellationToken);

            return new PaymentDto
            {
                PaymentId = payment.Id,
                PaymentNo = payment.PaymentNo,
                InvoiceId = payment.InvoiceId,
                PaymentMethod = payment.PaymentMethod,
                PaymentAmount = payment.PaymentAmount,
                PaymentDate = payment.PaymentDate,
                Status = payment.Status
            };
        }

        public async Task<PaginatedResponse<PaymentDto>> GetPaymentsAsync(int page, int pageSize, int? invoiceId = null, CancellationToken cancellationToken = default)
        {
            var query = _context.Payments.AsQueryable();

            if (invoiceId.HasValue)
                query = query.Where(p => p.InvoiceId == invoiceId.Value);

            var totalRecords = await query.CountAsync(cancellationToken);
            var payments = await query
                .OrderByDescending(p => p.PaymentDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            var paymentDtos = payments.Select(p => new PaymentDto
            {
                PaymentId = p.Id,
                PaymentNo = p.PaymentNo,
                InvoiceId = p.InvoiceId,
                PaymentMethod = p.PaymentMethod,
                PaymentAmount = p.PaymentAmount,
                PaymentDate = p.PaymentDate,
                Status = p.Status
            }).ToList();

            return new PaginatedResponse<PaymentDto>
            {
                Data = paymentDtos,
                Pagination = new PaginationInfo
                {
                    Page = page,
                    PageSize = pageSize,
                    TotalRecords = totalRecords,
                    TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize)
                }
            };
        }

        public async Task<PaymentDto> GetPaymentByIdAsync(int paymentId, CancellationToken cancellationToken = default)
        {
            var payment = await _paymentRepository.GetByIdAsync(paymentId, cancellationToken);
            if (payment == null)
                throw new KeyNotFoundException($"Payment with ID {paymentId} not found");

            return new PaymentDto
            {
                PaymentId = payment.Id,
                PaymentNo = payment.PaymentNo,
                InvoiceId = payment.InvoiceId,
                PaymentMethod = payment.PaymentMethod,
                PaymentAmount = payment.PaymentAmount,
                PaymentDate = payment.PaymentDate,
                Status = payment.Status
            };
        }

        #endregion

        #region Collection Management

        public async Task<CollectionDto> CreateCollectionAsync(NovieTech.API.Core.DTOs.Sales.CreateCollectionRequest request, CancellationToken cancellationToken = default)
        {
            var collection = new Collection
            {
                CustomerId = request.CustomerId,
                CollectionAmount = request.CollectionAmount,
                CollectionDate = request.CollectionDate,
                CollectionType = request.CollectionType,
                CollectionNo = $"COL-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().GetHashCode() % 1000:000}",
                Status = "Completed",
                CreatedAt = DateTime.UtcNow
            };

            await _collectionRepository.AddAsync(collection, cancellationToken);
            await _collectionRepository.SaveAsync(cancellationToken);

            return new CollectionDto
            {
                CollectionId = collection.Id,
                CollectionNo = collection.CollectionNo,
                CustomerId = collection.CustomerId,
                CollectionAmount = collection.CollectionAmount,
                CollectionDate = collection.CollectionDate,
                Status = collection.Status
            };
        }

        public async Task<PaginatedResponse<CollectionDto>> GetCollectionsAsync(int page, int pageSize, int? customerId = null, CancellationToken cancellationToken = default)
        {
            var query = _context.Collections.AsQueryable();

            if (customerId.HasValue)
                query = query.Where(c => c.CustomerId == customerId.Value);

            var totalRecords = await query.CountAsync(cancellationToken);
            var collections = await query
                .OrderByDescending(c => c.CollectionDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            var collectionDtos = collections.Select(c => new CollectionDto
            {
                CollectionId = c.Id,
                CollectionNo = c.CollectionNo,
                CustomerId = c.CustomerId,
                CollectionAmount = c.CollectionAmount,
                CollectionDate = c.CollectionDate,
                Status = c.Status
            }).ToList();

            return new PaginatedResponse<CollectionDto>
            {
                Data = collectionDtos,
                Pagination = new PaginationInfo
                {
                    Page = page,
                    PageSize = pageSize,
                    TotalRecords = totalRecords,
                    TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize)
                }
            };
        }

        #endregion

        #region Reports

        public async Task<SalesReportDto> GenerateSalesReportAsync(GenerateSalesReportRequest request, CancellationToken cancellationToken = default)
        {
            var invoices = await _context.Invoices
                .Where(i => i.InvoiceDate >= request.FromDate && i.InvoiceDate <= request.ToDate)
                .ToListAsync(cancellationToken);

            var totalSales = invoices.Sum(i => i.TotalAmount);
            var totalCollections = invoices.Sum(i => i.PaidAmount);

            return new SalesReportDto
            {
                ReportType = request.ReportType,
                GeneratedAt = DateTime.UtcNow,
                FromDate = request.FromDate,
                ToDate = request.ToDate,
                TotalSales = totalSales,
                TotalInvoices = invoices.Count,
                TotalCollections = totalCollections,
                Items = new List<ReportItemInfo>()
            };
        }

        #endregion
    }
}
