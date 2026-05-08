namespace NovieTech.API.Core.DTOs.HRM
{
    public class LeaveDto
    {
        public int LeaveRequestId { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public int LeaveTypeId { get; set; }
        public string LeaveType { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TotalDays { get; set; }
        public string Reason { get; set; }
        public string Status { get; set; }
        public string ApprovedBy { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public string ApprovalRemarks { get; set; }
    }

    public class CreateLeaveRequest
    {
        public int EmployeeId { get; set; }
        public int LeaveTypeId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Reason { get; set; }
    }

    public class ApproveLeaveRequest
    {
        public string ApprovalRemarks { get; set; }
    }

    public class RejectLeaveRequest
    {
        public string RejectionRemarks { get; set; }
    }
}
