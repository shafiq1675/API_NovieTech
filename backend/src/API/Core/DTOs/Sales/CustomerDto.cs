namespace NovieTech.API.Core.DTOs.Sales
{
    public class CustomerDto
    {
        public int CustomerId { get; set; }
        public string CustomerCode { get; set; }
        public string CustomerName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string CustomerType { get; set; }
        public decimal CreditLimit { get; set; }
        public decimal AvailableCredit { get; set; }
        public decimal TotalOutstanding { get; set; }
        public string Status { get; set; }
    }

    public class CreateCustomerRequest
    {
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
    }

    public class UpdateCustomerRequest
    {
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public decimal CreditLimit { get; set; }
        public string Status { get; set; }
    }
}
