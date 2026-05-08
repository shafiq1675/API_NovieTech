namespace NovieTech.API.Infrastructure.Models.HRM
{
    public class FamilyMember : Common.BaseEntity
    {
        public int EmployeeId { get; set; }
        public string MemberName { get; set; }
        public string Relationship { get; set; }
        public DateTime DateOfBirth { get; set; }
        public bool IsDependent { get; set; }

        // Navigation properties
        public virtual Employee Employee { get; set; }
    }
}
