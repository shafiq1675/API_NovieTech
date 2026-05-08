namespace NovieTech.API.Infrastructure.Models.HRM
{
    public class Employee : Common.BaseEntity
    {
        public string EmployeeCode { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; }
        public int BranchId { get; set; }
        public int DepartmentId { get; set; }
        public int DesignationId { get; set; }
        public string EmploymentType { get; set; } = "Permanent";
        public DateTime JoiningDate { get; set; }
        public int? ReportingManagerId { get; set; }
        public int? SalaryStructureId { get; set; }
        public string Status { get; set; } = "Active";

        // Navigation properties
        public virtual Common.Branch Branch { get; set; }
        public virtual Department Department { get; set; }
        public virtual Designation Designation { get; set; }
        public virtual Employee ReportingManager { get; set; }
        public virtual ICollection<FamilyMember> FamilyMembers { get; set; } = new List<FamilyMember>();
        public virtual ICollection<Education> EducationHistory { get; set; } = new List<Education>();
        public virtual ICollection<LeaveRequest> LeaveRequests { get; set; } = new List<LeaveRequest>();
        public virtual ICollection<Attendance> AttendanceRecords { get; set; } = new List<Attendance>();
        public virtual ICollection<EmployeeKPI> KPIs { get; set; } = new List<EmployeeKPI>();
    }
}
