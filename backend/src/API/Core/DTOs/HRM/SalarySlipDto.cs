namespace NovieTech.API.Core.DTOs.HRM
{
    public class SalarySlipDto
    {
        public int SalarySlipId { get; set; }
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
        public string Status { get; set; }
    }

    public class GenerateSalarySlipRequest
    {
        public int EmployeeId { get; set; }
        public DateTime SalaryMonth { get; set; }
    }
}
