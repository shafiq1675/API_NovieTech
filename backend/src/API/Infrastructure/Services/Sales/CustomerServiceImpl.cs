using Microsoft.EntityFrameworkCore;
using NovieTech.API.Core.DTOs.Common;
using NovieTech.API.Core.DTOs.Sales;
using NovieTech.API.Core.Interfaces;
using NovieTech.API.Infrastructure.Data;
using NovieTech.API.Infrastructure.Models.Sales;

namespace NovieTech.API.Infrastructure.Services.Sales
{
    public class CustomerServiceImpl : ICustomerService
    {
        private readonly AppDbContext _context;
        private readonly IRepository<Customer> _customerRepository;

        public CustomerServiceImpl(AppDbContext context, IRepository<Customer> customerRepository)
        {
            _context = context;
            _customerRepository = customerRepository;
        }

        public async Task<PaginatedResponse<CustomerDto>> GetCustomersAsync(int page, int pageSize, string searchTerm = null, string customerType = null, int? branchId = null, string status = null, CancellationToken cancellationToken = default)
        {
            var query = _context.Customers.AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
                query = query.Where(c => c.CustomerName.Contains(searchTerm) || c.CustomerCode.Contains(searchTerm) || c.Email.Contains(searchTerm));

            if (!string.IsNullOrEmpty(customerType))
                query = query.Where(c => c.CustomerType == customerType);

            if (!string.IsNullOrEmpty(status))
                query = query.Where(c => c.Status == status);

            var totalRecords = await query.CountAsync(cancellationToken);
            var customers = await query
                .OrderBy(c => c.CustomerCode)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            var customerDtos = customers.Select(c => new CustomerDto
            {
                CustomerId = c.Id,
                CustomerCode = c.CustomerCode,
                CustomerName = c.CustomerName,
                Email = c.Email,
                PhoneNumber = c.PhoneNumber,
                CustomerType = c.CustomerType,
                CreditLimit = c.CreditLimit,
                AvailableCredit = c.AvailableCredit,
                TotalOutstanding = c.TotalOutstanding,
                Status = c.Status
            }).ToList();

            return new PaginatedResponse<CustomerDto>
            {
                Data = customerDtos,
                Pagination = new PaginationInfo
                {
                    Page = page,
                    PageSize = pageSize,
                    TotalRecords = totalRecords,
                    TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize)
                }
            };
        }

        public async Task<CustomerDetailDto> GetCustomerByIdAsync(int customerId, CancellationToken cancellationToken = default)
        {
            var customer = await _context.Customers
                .Include(c => c.Invoices)
                .FirstOrDefaultAsync(c => c.Id == customerId, cancellationToken);

            if (customer == null)
                throw new KeyNotFoundException($"Customer with ID {customerId} not found");

            return new CustomerDetailDto
            {
                CustomerId = customer.Id,
                CustomerCode = customer.CustomerCode,
                CustomerName = customer.CustomerName,
                Email = customer.Email,
                PhoneNumber = customer.PhoneNumber,
                CustomerType = customer.CustomerType,
                BillingAddress = customer.BillingAddress,
                City = customer.City,
                State = customer.State,
                PinCode = customer.PinCode,
                CreditLimit = customer.CreditLimit,
                AvailableCredit = customer.AvailableCredit,
                TotalOutstanding = customer.TotalOutstanding,
                Status = customer.Status
            };
        }

        public async Task<CustomerDto> CreateCustomerAsync(NovieTech.API.Core.DTOs.Sales.CreateCustomerRequest request, CancellationToken cancellationToken = default)
        {
            if (await _context.Customers.AnyAsync(c => c.CustomerCode == request.CustomerCode, cancellationToken))
                throw new InvalidOperationException("Customer code already exists");

            var customer = new Customer
            {
                CustomerCode = request.CustomerCode,
                CustomerName = request.CustomerName,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                CustomerType = request.CustomerType,
                BillingAddress = request.BillingAddress,
                City = request.City,
                State = request.State,
                PinCode = request.PinCode,
                CreditLimit = request.CreditLimit,
                AvailableCredit = request.CreditLimit,
                TotalOutstanding = 0,
                Status = "Active",
                CreatedAt = DateTime.UtcNow
            };

            await _customerRepository.AddAsync(customer, cancellationToken);
            await _customerRepository.SaveAsync(cancellationToken);

            return new CustomerDto
            {
                CustomerId = customer.Id,
                CustomerCode = customer.CustomerCode,
                CustomerName = customer.CustomerName,
                Email = customer.Email,
                PhoneNumber = customer.PhoneNumber,
                CustomerType = customer.CustomerType,
                CreditLimit = customer.CreditLimit,
                AvailableCredit = customer.AvailableCredit,
                Status = customer.Status
            };
        }

        public async Task<CustomerDto> UpdateCustomerAsync(int customerId, NovieTech.API.Core.DTOs.Sales.UpdateCustomerRequest request, CancellationToken cancellationToken = default)
        {
            var customer = await _customerRepository.GetByIdAsync(customerId, cancellationToken);
            if (customer == null)
                throw new KeyNotFoundException($"Customer with ID {customerId} not found");

            customer.Email = request.Email ?? customer.Email;
            customer.PhoneNumber = request.PhoneNumber ?? customer.PhoneNumber;
            customer.CreditLimit = request.CreditLimit > 0 ? request.CreditLimit : customer.CreditLimit;
            customer.Status = request.Status ?? customer.Status;
            customer.UpdatedAt = DateTime.UtcNow;

            _customerRepository.Update(customer);
            await _customerRepository.SaveAsync(cancellationToken);

            return new CustomerDto
            {
                CustomerId = customer.Id,
                CustomerCode = customer.CustomerCode,
                CustomerName = customer.CustomerName,
                Email = customer.Email,
                PhoneNumber = customer.PhoneNumber,
                CustomerType = customer.CustomerType,
                CreditLimit = customer.CreditLimit,
                AvailableCredit = customer.AvailableCredit,
                Status = customer.Status
            };
        }

        public async Task<PaginatedResponse<CustomerInvoiceDto>> GetCustomerInvoicesAsync(int customerId, int page, int pageSize, string status = null, CancellationToken cancellationToken = default)
        {
            var query = _context.Invoices.Where(i => i.CustomerId == customerId);

            if (!string.IsNullOrEmpty(status))
                query = query.Where(i => i.PaymentStatus == status);

            var totalRecords = await query.CountAsync(cancellationToken);
            var invoices = await query
                .OrderByDescending(i => i.InvoiceDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            var invoiceDtos = invoices.Select(i => new CustomerInvoiceDto
            {
                InvoiceId = i.Id,
                InvoiceNo = i.InvoiceNo,
                InvoiceDate = i.InvoiceDate,
                TotalAmount = i.TotalAmount,
                PaidAmount = i.PaidAmount,
                OutstandingAmount = i.OutstandingAmount,
                PaymentStatus = i.PaymentStatus
            }).ToList();

            return new PaginatedResponse<CustomerInvoiceDto>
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

        public async Task<decimal> GetAvailableCreditAsync(int customerId, CancellationToken cancellationToken = default)
        {
            var customer = await _customerRepository.GetByIdAsync(customerId, cancellationToken);
            if (customer == null)
                throw new KeyNotFoundException($"Customer with ID {customerId} not found");

            return customer.AvailableCredit;
        }
    }
}
