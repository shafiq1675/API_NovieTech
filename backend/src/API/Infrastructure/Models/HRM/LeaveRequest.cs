namespace NovieTech.API.Infrastructure.Models.HRM
{
    public class LeaveRequest : Common.BaseEntity
    {
        public int EmployeeId { get; set; }
        public int LeaveTypeId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TotalDays { get; set; }
        public string Reason { get; set; }
        public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected
        public int? ApprovedById { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public string ApprovalRemarks { get; set; }

        // Navigation properties
        public virtual Employee Employee { get; set; }
        public virtual LeaveType LeaveType { get; set; }
    }
}
