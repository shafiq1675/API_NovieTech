using NovieTech.API.Core.DTOs.HRM;
using NovieTech.API.Core.DTOs.Common;

namespace NovieTech.API.Core.Interfaces
{
    public interface IHRMService
    {
        // Employee Management
        Task<PaginatedResponse<EmployeeDto>> GetEmployeesAsync(int? branchId = null, int? departmentId = null, string status = null, int page = 1, int pageSize = 50);
        Task<EmployeeDto> GetEmployeeByIdAsync(int employeeId);
        Task<EmployeeDto> CreateEmployeeAsync(CreateEmployeeRequest request);
        Task<EmployeeDetailsDto> GetEmployeeDetailsAsync(int employeeId);
        
        // Leave Management
        Task<PaginatedResponse<LeaveDto>> GetLeavesAsync(int? employeeId = null, string status = null, int? year = null, int? month = null, int page = 1);
        Task<LeaveDto> CreateLeaveRequestAsync(CreateLeaveRequest request);
        Task<LeaveDto> ApproveLeaveAsync(int leaveRequestId, ApproveLeaveRequest request);
        
        // Attendance Management
        Task<PaginatedResponse<AttendanceDto>> GetAttendanceAsync(int? employeeId = null, DateTime? fromDate = null, DateTime? toDate = null, int? branchId = null, int page = 1);
        
        // Salary Management
        Task<SalarySlipDto> GenerateSalarySlipAsync(GenerateSalarySlipRequest request);
        Task<SalarySlipDto> GetSalarySlipAsync(int salarySlipId);
        
        // KPI Management
        Task<List<EmployeeKPIDto>> GetEmployeeKPIsAsync(int employeeId);
    }
}
