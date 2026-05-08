namespace NovieTech.API.Infrastructure.Models.HRM
{
    public class EmployeeKPI : Common.BaseEntity
    {
        public int EmployeeId { get; set; }
        public int KPIId { get; set; }
        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }
        public decimal TargetValue { get; set; }
        public decimal AchievedValue { get; set; }
        public decimal Percentage { get; set; }
        public string Status { get; set; } = "InProgress"; // InProgress, Completed, OnTrack, OffTrack

        // Navigation properties
        public virtual Employee Employee { get; set; }
        public virtual KPI KPI { get; set; }
    }
}
