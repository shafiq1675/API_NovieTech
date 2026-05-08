namespace NovieTech.API.Infrastructure.Models.HRM
{
    public class Education : Common.BaseEntity
    {
        public int EmployeeId { get; set; }
        public string InstitutionName { get; set; }
        public string Degree { get; set; }
        public string Field { get; set; }
        public int GraduationYear { get; set; }
        public decimal? GradePercentage { get; set; }

        // Navigation properties
        public virtual Employee Employee { get; set; }
    }
}
