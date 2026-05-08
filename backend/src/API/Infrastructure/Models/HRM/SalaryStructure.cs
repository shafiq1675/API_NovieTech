namespace NovieTech.API.Infrastructure.Models.HRM
{
    public class SalaryStructure : Common.BaseEntity
    {
        public string StructureName { get; set; }
        public string StructureCode { get; set; }
        public decimal BasicSalary { get; set; }
        public decimal DA { get; set; }
        public decimal HRA { get; set; }
        public decimal OtherAllowances { get; set; }
        public decimal PF { get; set; }
        public decimal TDS { get; set; }
        public string Status { get; set; } = "Active";
    }
}
