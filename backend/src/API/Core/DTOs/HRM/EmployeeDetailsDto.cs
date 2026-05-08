namespace NovieTech.API.Core.DTOs.HRM
{
    public class FamilyMemberDto
    {
        public int FamilyMemberId { get; set; }
        public int EmployeeId { get; set; }
        public string MemberName { get; set; }
        public string Relationship { get; set; }
        public DateTime DateOfBirth { get; set; }
        public bool IsDependent { get; set; }
    }

    public class EducationDto
    {
        public int EducationId { get; set; }
        public int EmployeeId { get; set; }
        public string InstitutionName { get; set; }
        public string Degree { get; set; }
        public string Field { get; set; }
        public int GraduationYear { get; set; }
        public decimal? GradePercentage { get; set; }
    }

    public class EmployeeDetailsDto
    {
        public int EmployeeId { get; set; }
        public List<FamilyMemberDto> FamilyMembers { get; set; } = new List<FamilyMemberDto>();
        public List<EducationDto> EducationHistory { get; set; } = new List<EducationDto>();
    }

    public class EmployeeFamily
    {
        public int FamilyMemberId { get; set; }
        public int EmployeeId { get; set; }
        public string MemberName { get; set; }
        public string Relationship { get; set; }
        public DateTime DateOfBirth { get; set; }
        public bool IsDependent { get; set; }
    }

    public class EmployeeEducation
    {
        public int EducationId { get; set; }
        public int EmployeeId { get; set; }
        public string InstitutionName { get; set; }
        public string Degree { get; set; }
        public string Field { get; set; }
        public int GraduationYear { get; set; }
        public decimal? GradePercentage { get; set; }
    }
}
