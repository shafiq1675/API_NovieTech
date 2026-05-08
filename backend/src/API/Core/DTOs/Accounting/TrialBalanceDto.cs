namespace NovieTech.API.Core.DTOs.Accounting
{
    public class TrialBalanceDto
    {
        public DateTime AsOfDate { get; set; }
        public List<TrialBalanceLineDto> Ledgers { get; set; } = new List<TrialBalanceLineDto>();
        public decimal TotalDebit { get; set; }
        public decimal TotalCredit { get; set; }
        public bool IsBalanced { get; set; }
    }

    public class TrialBalanceLineDto
    {
        public int LedgerId { get; set; }
        public string LedgerName { get; set; }
        public string LedgerGroup { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
    }
}
