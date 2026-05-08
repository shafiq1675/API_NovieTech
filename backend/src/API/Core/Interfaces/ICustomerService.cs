using NovieTech.API.Core.DTOs.Common;
using NovieTech.API.Core.DTOs.Sales;

namespace NovieTech.API.Core.Interfaces
{
    public interface ICustomerService
    {
        Task<PaginatedResponse<CustomerDto>> GetCustomersAsync(int page, int pageSize, string searchTerm = null, string customerType = null, int? branchId = null, string status = null, CancellationToken cancellationToken = default);
        Task<CustomerDetailDto> GetCustomerByIdAsync(int customerId, CancellationToken cancellationToken = default);
        Task<CustomerDto> CreateCustomerAsync(CreateCustomerRequest request, CancellationToken cancellationToken = default);
        Task<CustomerDto> UpdateCustomerAsync(int customerId, UpdateCustomerRequest request, CancellationToken cancellationToken = default);
        Task<PaginatedResponse<CustomerInvoiceDto>> GetCustomerInvoicesAsync(int customerId, int page, int pageSize, string status = null, CancellationToken cancellationToken = default);
        Task<decimal> GetAvailableCreditAsync(int customerId, CancellationToken cancellationToken = default);
    }

    public class CustomerDetailDto
    {
        public int CustomerId { get; set; }
        public string CustomerCode { get; set; }
        public string CustomerName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string CustomerType { get; set; }
        public string BillingAddress { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string PinCode { get; set; }
        public decimal CreditLimit { get; set; }
        public decimal AvailableCredit { get; set; }
        public decimal TotalOutstanding { get; set; }
        public List<CustomerContactInfo> Contacts { get; set; } = new List<CustomerContactInfo>();
        public List<RecentTransactionInfo> RecentTransactions { get; set; } = new List<RecentTransactionInfo>();
        public string Status { get; set; }
    }

    public class CustomerContactInfo
    {
        public string ContactName { get; set; }
        public string ContactPhone { get; set; }
        public string ContactEmail { get; set; }
    }

    public class RecentTransactionInfo
    {
        public int TransactionId { get; set; }
        public DateTime TransactionDate { get; set; }
        public string TransactionType { get; set; }
        public decimal Amount { get; set; }
    }

    public class CustomerInvoiceDto
    {
        public int InvoiceId { get; set; }
        public string InvoiceNo { get; set; }
        public DateTime InvoiceDate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal OutstandingAmount { get; set; }
        public string PaymentStatus { get; set; }
    }
}
