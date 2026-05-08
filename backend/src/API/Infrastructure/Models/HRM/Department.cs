namespace NovieTech.API.Infrastructure.Models.HRM
{
    public class Department : Common.BaseEntity
    {
        public string DepartmentCode { get; set; }
        public string DepartmentName { get; set; }
        public string Description { get; set; }
        public string Status { get; set; } = "Active";

        // Navigation properties
        public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}
