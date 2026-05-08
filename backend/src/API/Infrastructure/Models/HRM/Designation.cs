namespace NovieTech.API.Infrastructure.Models.HRM
{
    public class Designation : Common.BaseEntity
    {
        public string DesignationCode { get; set; }
        public string DesignationName { get; set; }
        public string Description { get; set; }
        public string Status { get; set; } = "Active";

        // Navigation properties
        public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}
