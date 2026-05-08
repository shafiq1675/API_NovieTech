using NovieTech.API.Core.DTOs.Common;
using NovieTech.API.Core.DTOs.HRM;

namespace NovieTech.API.Core.Interfaces
{
    public interface IHRService
    {
        // Employee Management
        Task<PaginatedResponse<EmployeeDto>> GetEmployeesAsync(int page, int pageSize, int? branchId = null, int? departmentId = null, string status = null, CancellationToken cancellationToken = default);
        Task<EmployeeDetailsDto> GetEmployeeByIdAsync(int employeeId, CancellationToken cancellationToken = default);
        Task<EmployeeDto> CreateEmployeeAsync(CreateEmployeeRequest request, CancellationToken cancellationToken = default);
        Task<EmployeeDto> UpdateEmployeeAsync(int employeeId, UpdateEmployeeRequest request, CancellationToken cancellationToken = default);

        // Family Information
        Task<EmployeeFamily> GetEmployeeFamilyAsync(int employeeId, CancellationToken cancellationToken = default);

        // Education Information
        Task<EmployeeEducation> GetEmployeeEducationAsync(int employeeId, CancellationToken cancellationToken = default);

        // Leave Management
        Task<PaginatedResponse<LeaveDto>> GetLeavesAsync(int? employeeId = null, string status = null, int? year = null, int? month = null, int page = 1, int pageSize = 50, CancellationToken cancellationToken = default);
        Task<LeaveDto> GetLeaveByIdAsync(int leaveRequestId, CancellationToken cancellationToken = default);
        Task<LeaveDto> CreateLeaveAsync(CreateLeaveRequest request, CancellationToken cancellationToken = default);
        Task<LeaveDto> ApproveLeaveAsync(int leaveRequestId, ApproveLeaveRequest request, CancellationToken cancellationToken = default);
        Task<LeaveDto> RejectLeaveAsync(int leaveRequestId, RejectLeaveRequest request, CancellationToken cancellationToken = default);

        // Attendance Management
        Task<PaginatedResponse<AttendanceDto>> GetAttendanceAsync(int? employeeId = null, DateTime? fromDate = null, DateTime? toDate = null, int? branchId = null, int page = 1, int pageSize = 50, CancellationToken cancellationToken = default);
        Task<AttendanceDto> RecordAttendanceAsync(RecordAttendanceRequest request, CancellationToken cancellationToken = default);

        // Salary Management
        Task<SalarySlipDto> GenerateSalarySlipAsync(int employeeId, string salaryMonth, CancellationToken cancellationToken = default);
        Task<SalarySlipDto> GetSalarySlipAsync(int salarySlipId, CancellationToken cancellationToken = default);

        // KPI Management
        Task<EmployeeKPIResponse> GetEmployeeKPIAsync(int employeeId, CancellationToken cancellationToken = default);
    }
}
