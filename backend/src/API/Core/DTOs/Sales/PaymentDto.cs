namespace NovieTech.API.Core.DTOs.Sales
{
    public class PaymentDto
    {
        public int PaymentId { get; set; }
        public string PaymentNo { get; set; }
        public int InvoiceId { get; set; }
        public int CustomerId { get; set; }
        public DateTime PaymentDate { get; set; }
        public string PaymentMethod { get; set; }
        public decimal PaymentAmount { get; set; }
        public string ReferenceNumber { get; set; }
        public string Status { get; set; }
    }

    public class CreatePaymentRequest
    {
        public int InvoiceId { get; set; }
        public string PaymentMethod { get; set; }
        public decimal PaymentAmount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string ReferenceNumber { get; set; }
        public string ReferenceNo { get; set; }
    }
}
