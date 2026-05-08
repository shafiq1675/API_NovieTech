namespace NovieTech.API.Infrastructure.Models.HRM
{
    public class KPI : Common.BaseEntity
    {
        public string KPICode { get; set; }
        public string KPIName { get; set; }
        public string KPIType { get; set; }
        public string Description { get; set; }
        public string Status { get; set; } = "Active";
    }
}
