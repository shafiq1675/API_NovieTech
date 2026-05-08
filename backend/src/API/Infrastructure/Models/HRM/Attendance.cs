namespace NovieTech.API.Infrastructure.Models.HRM
{
    public class Attendance : Common.BaseEntity
    {
        public int EmployeeId { get; set; }
        public DateTime AttendanceDate { get; set; }
        public TimeSpan CheckInTime { get; set; }
        public TimeSpan? CheckOutTime { get; set; }
        public string Status { get; set; } = "Present"; // Present, Absent, Late, LeaveApproved, LeaveRejected
        public decimal WorkingHours { get; set; }
        public string Remarks { get; set; }

        // Navigation properties
        public virtual Employee Employee { get; set; }
    }
}
