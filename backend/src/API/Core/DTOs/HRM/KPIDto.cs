namespace NovieTech.API.Core.DTOs.HRM
{
    public class EmployeeKPIDto
    {
        public int EmployeeKPIId { get; set; }
        public int EmployeeId { get; set; }
        public string KPIName { get; set; }
        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }
        public decimal TargetValue { get; set; }
        public decimal AchievedValue { get; set; }
        public decimal Percentage { get; set; }
        public string Status { get; set; }
    }

    public class KPIDto
    {
        public int KPIId { get; set; }
        public string KPIName { get; set; }
        public decimal TargetValue { get; set; }
        public decimal AchievedValue { get; set; }
        public string Status { get; set; }
    }

    public class EmployeeKPIResponse
    {
        public int EmployeeId { get; set; }
        public List<KPIDto> KPIs { get; set; } = new List<KPIDto>();
    }
}
