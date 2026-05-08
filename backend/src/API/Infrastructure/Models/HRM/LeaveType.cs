namespace NovieTech.API.Infrastructure.Models.HRM
{
    public class LeaveType : Common.BaseEntity
    {
        public string LeaveTypeCode { get; set; }
        public string LeaveTypeName { get; set; }
        public int DaysPerYear { get; set; }
        public string Description { get; set; }
        public string Status { get; set; } = "Active";

        // Navigation properties
        public virtual ICollection<LeaveRequest> LeaveRequests { get; set; } = new List<LeaveRequest>();
    }
}
