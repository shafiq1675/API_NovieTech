namespace NovieTech.API.Infrastructure.Models.HRM
{
    public class SalarySlip : Common.BaseEntity
    {
        public int EmployeeId { get; set; }
        public DateTime SalaryMonth { get; set; }
        public decimal BasicSalary { get; set; }
        public decimal DA { get; set; }
        public decimal HRA { get; set; }
        public decimal OtherAllowances { get; set; }
        public decimal TotalEarnings { get; set; }
        public decimal PF { get; set; }
        public decimal TDS { get; set; }
        public decimal OtherDeductions { get; set; }
        public decimal TotalDeductions { get; set; }
        public decimal NetSalary { get; set; }
        public string Status { get; set; } = "Draft"; // Draft, Submitted, Approved, Paid

        // Navigation properties
        public virtual Employee Employee { get; set; }
    }
}
