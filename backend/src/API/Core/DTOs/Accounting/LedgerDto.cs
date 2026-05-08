namespace NovieTech.API.Core.DTOs.Accounting
{
    public class LedgerDto
    {
        public int LedgerId { get; set; }
        public string LedgerCode { get; set; }
        public string LedgerName { get; set; }
        public int LedgerGroupId { get; set; }
        public string LedgerGroup { get; set; }
        public string LedgerType { get; set; }
        public decimal OpeningBalance { get; set; }
        public decimal CurrentBalance { get; set; }
        public string Status { get; set; }
    }

    public class LedgerBalanceDto
    {
        public int LedgerId { get; set; }
        public string LedgerName { get; set; }
        public decimal OpeningBalance { get; set; }
        public decimal TotalDebit { get; set; }
        public decimal TotalCredit { get; set; }
        public decimal ClosingBalance { get; set; }
    }

    public class CreateLedgerRequest
    {
        public string LedgerCode { get; set; }
        public string LedgerName { get; set; }
        public int LedgerGroupId { get; set; }
        public string LedgerType { get; set; }
        public decimal OpeningBalance { get; set; }
    }
}
