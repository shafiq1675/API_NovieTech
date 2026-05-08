using Microsoft.EntityFrameworkCore;
using NovieTech.API.Core.DTOs.Common;
using NovieTech.API.Core.DTOs.HRM;
using NovieTech.API.Core.Interfaces;
using NovieTech.API.Infrastructure.Data;
using NovieTech.API.Infrastructure.Models.HRM;

namespace NovieTech.API.Infrastructure.Services.HRM
{
    public class HRServiceImpl : IHRService
    {
        private readonly AppDbContext _context;
        private readonly IRepository<Employee> _employeeRepository;
        private readonly IRepository<LeaveRequest> _leaveRepository;
        private readonly IRepository<Attendance> _attendanceRepository;
        private readonly IRepository<SalarySlip> _salaryRepository;

        public HRServiceImpl(AppDbContext context, IRepository<Employee> employeeRepository, 
            IRepository<LeaveRequest> leaveRepository, IRepository<Attendance> attendanceRepository,
            IRepository<SalarySlip> salaryRepository)
        {
            _context = context;
            _employeeRepository = employeeRepository;
            _leaveRepository = leaveRepository;
            _attendanceRepository = attendanceRepository;
            _salaryRepository = salaryRepository;
        }

        #region Employee Management

        public async Task<PaginatedResponse<EmployeeDto>> GetEmployeesAsync(int page, int pageSize, int? branchId = null, int? departmentId = null, string status = null, CancellationToken cancellationToken = default)
        {
            var query = _context.Employees
                .Include(e => e.Branch)
                .Include(e => e.Department)
                .Include(e => e.Designation)
                .AsQueryable();

            if (branchId.HasValue)
                query = query.Where(e => e.BranchId == branchId.Value);

            if (departmentId.HasValue)
                query = query.Where(e => e.DepartmentId == departmentId.Value);

            if (!string.IsNullOrEmpty(status))
                query = query.Where(e => e.Status == status);

            var totalRecords = await query.CountAsync(cancellationToken);
            var employees = await query
                .OrderBy(e => e.EmployeeCode)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            var employeeDtos = employees.Select(MapToEmployeeDto).ToList();

            return new PaginatedResponse<EmployeeDto>
            {
                Data = employeeDtos,
                Pagination = new PaginationInfo
                {
                    Page = page,
                    PageSize = pageSize,
                    TotalRecords = totalRecords,
                    TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize)
                }
            };
        }

        public async Task<EmployeeDetailsDto> GetEmployeeByIdAsync(int employeeId, CancellationToken cancellationToken = default)
        {
            var employee = await _context.Employees
                .Include(e => e.Branch)
                .Include(e => e.Department)
                .Include(e => e.Designation)
                .Include(e => e.ReportingManager)
                .FirstOrDefaultAsync(e => e.Id == employeeId, cancellationToken);

            if (employee == null)
                throw new KeyNotFoundException($"Employee with ID {employeeId} not found");

            return MapToEmployeeDetailsDto(employee);
        }

        public async Task<EmployeeDto> CreateEmployeeAsync(CreateEmployeeRequest request, CancellationToken cancellationToken = default)
        {
            var employee = new Employee
            {
                EmployeeCode = request.EmployeeCode,
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                DateOfBirth = request.DateOfBirth,
                Gender = request.Gender,
                BranchId = request.BranchId,
                DepartmentId = request.DepartmentId,
                DesignationId = request.DesignationId,
                EmploymentType = request.EmploymentType,
                JoiningDate = request.JoiningDate,
                ReportingManagerId = request.ReportingManagerId,
                SalaryStructureId = request.SalaryStructureId,
                Status = "Active",
                CreatedAt = DateTime.UtcNow
            };

            await _employeeRepository.AddAsync(employee, cancellationToken);
            await _employeeRepository.SaveAsync(cancellationToken);

            var createdEmployee = await _context.Employees
                .Include(e => e.Branch)
                .Include(e => e.Department)
                .Include(e => e.Designation)
                .FirstOrDefaultAsync(e => e.Id == employee.Id, cancellationToken);

            return MapToEmployeeDto(createdEmployee);
        }

        public async Task<EmployeeDto> UpdateEmployeeAsync(int employeeId, UpdateEmployeeRequest request, CancellationToken cancellationToken = default)
        {
            var employee = await _employeeRepository.GetByIdAsync(employeeId, cancellationToken);
            if (employee == null)
                throw new KeyNotFoundException($"Employee with ID {employeeId} not found");

            employee.Email = request.Email ?? employee.Email;
            employee.PhoneNumber = request.PhoneNumber ?? employee.PhoneNumber;
            employee.ReportingManagerId = request.ReportingManagerId ?? employee.ReportingManagerId;
            employee.Status = request.Status ?? employee.Status;
            employee.UpdatedAt = DateTime.UtcNow;

            _employeeRepository.Update(employee);
            await _employeeRepository.SaveAsync(cancellationToken);

            var updatedEmployee = await _context.Employees
                .Include(e => e.Branch)
                .Include(e => e.Department)
                .Include(e => e.Designation)
                .FirstOrDefaultAsync(e => e.Id == employeeId, cancellationToken);

            return MapToEmployeeDto(updatedEmployee);
        }

        #endregion

        #region Family & Education

        public async Task<EmployeeFamily> GetEmployeeFamilyAsync(int employeeId, CancellationToken cancellationToken = default)
        {
            var familyMembers = await _context.FamilyMembers
                .Where(f => f.EmployeeId == employeeId)
                .ToListAsync(cancellationToken);

            return new EmployeeFamily
            {
                EmployeeId = employeeId,
                MemberName = null,
                Relationship = null,
                DateOfBirth = DateTime.MinValue,
                IsDependent = false
            };
        }

        public async Task<EmployeeEducation> GetEmployeeEducationAsync(int employeeId, CancellationToken cancellationToken = default)
        {
            var education = await _context.EducationHistory
                .Where(e => e.EmployeeId == employeeId)
                .ToListAsync(cancellationToken);

            return new EmployeeEducation
            {
                EmployeeId = employeeId,
                InstitutionName = null,
                Degree = null,
                Field = null,
                GraduationYear = 0,
                GradePercentage = null
            };
        }

        #endregion

        #region Leave Management

        public async Task<PaginatedResponse<LeaveDto>> GetLeavesAsync(int? employeeId = null, string status = null, int? year = null, int? month = null, int page = 1, int pageSize = 50, CancellationToken cancellationToken = default)
        {
            var query = _context.LeaveRequests
                .Include(l => l.Employee)
                .Include(l => l.LeaveType)
                .AsQueryable();

            if (employeeId.HasValue)
                query = query.Where(l => l.EmployeeId == employeeId.Value);

            if (!string.IsNullOrEmpty(status))
                query = query.Where(l => l.Status == status);

            if (year.HasValue)
                query = query.Where(l => l.StartDate.Year == year.Value);

            if (month.HasValue)
                query = query.Where(l => l.StartDate.Month == month.Value);

            var totalRecords = await query.CountAsync(cancellationToken);
            var leaves = await query
                .OrderByDescending(l => l.StartDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            var leaveDtos = leaves.Select(l => new LeaveDto
            {
                LeaveRequestId = l.Id,
                EmployeeId = l.EmployeeId,
                EmployeeName = $"{l.Employee.FirstName} {l.Employee.LastName}",
                LeaveType = l.LeaveType.LeaveTypeName,
                StartDate = l.StartDate,
                EndDate = l.EndDate,
                TotalDays = (l.EndDate - l.StartDate).Days + 1,
                Reason = l.Reason,
                Status = l.Status,
                ApprovalDate = l.ApprovalDate
            }).ToList();

            return new PaginatedResponse<LeaveDto>
            {
                Data = leaveDtos,
                Pagination = new PaginationInfo
                {
                    Page = page,
                    PageSize = pageSize,
                    TotalRecords = totalRecords,
                    TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize)
                }
            };
        }

        public async Task<LeaveDto> GetLeaveByIdAsync(int leaveRequestId, CancellationToken cancellationToken = default)
        {
            var leave = await _context.LeaveRequests
                .Include(l => l.Employee)
                .Include(l => l.LeaveType)
                .FirstOrDefaultAsync(l => l.Id == leaveRequestId, cancellationToken);

            if (leave == null)
                throw new KeyNotFoundException($"Leave request with ID {leaveRequestId} not found");

            return new LeaveDto
            {
                LeaveRequestId = leave.Id,
                EmployeeId = leave.EmployeeId,
                EmployeeName = $"{leave.Employee.FirstName} {leave.Employee.LastName}",
                LeaveType = leave.LeaveType.LeaveTypeName,
                StartDate = leave.StartDate,
                EndDate = leave.EndDate,
                TotalDays = (leave.EndDate - leave.StartDate).Days + 1,
                Reason = leave.Reason,
                Status = leave.Status,
                ApprovalDate = leave.ApprovalDate
            };
        }

        public async Task<LeaveDto> CreateLeaveAsync(CreateLeaveRequest request, CancellationToken cancellationToken = default)
        {
            var leave = new LeaveRequest
            {
                EmployeeId = request.EmployeeId,
                LeaveTypeId = request.LeaveTypeId,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                TotalDays = (request.EndDate - request.StartDate).Days + 1,
                Reason = request.Reason,
                Status = "Pending",
                CreatedAt = DateTime.UtcNow
            };

            await _leaveRepository.AddAsync(leave, cancellationToken);
            await _leaveRepository.SaveAsync(cancellationToken);

            var createdLeave = await _context.LeaveRequests
                .Include(l => l.Employee)
                .Include(l => l.LeaveType)
                .FirstOrDefaultAsync(l => l.Id == leave.Id, cancellationToken);

            return new LeaveDto
            {
                LeaveRequestId = createdLeave.Id,
                EmployeeId = createdLeave.EmployeeId,
                EmployeeName = $"{createdLeave.Employee.FirstName} {createdLeave.Employee.LastName}",
                LeaveType = createdLeave.LeaveType.LeaveTypeName,
                StartDate = createdLeave.StartDate,
                EndDate = createdLeave.EndDate,
                TotalDays = (createdLeave.EndDate - createdLeave.StartDate).Days + 1,
                Reason = createdLeave.Reason,
                Status = createdLeave.Status
            };
        }

        public async Task<LeaveDto> ApproveLeaveAsync(int leaveRequestId, ApproveLeaveRequest request, CancellationToken cancellationToken = default)
        {
            var leave = await _leaveRepository.GetByIdAsync(leaveRequestId, cancellationToken);
            if (leave == null)
                throw new KeyNotFoundException($"Leave request with ID {leaveRequestId} not found");

            leave.Status = "Approved";
            leave.ApprovalRemarks = request.ApprovalRemarks;
            leave.ApprovalDate = DateTime.UtcNow;
            leave.UpdatedAt = DateTime.UtcNow;

            _leaveRepository.Update(leave);
            await _leaveRepository.SaveAsync(cancellationToken);

            var updatedLeave = await _context.LeaveRequests
                .Include(l => l.Employee)
                .Include(l => l.LeaveType)
                .FirstOrDefaultAsync(l => l.Id == leaveRequestId, cancellationToken);

            return new LeaveDto
            {
                LeaveRequestId = updatedLeave.Id,
                EmployeeId = updatedLeave.EmployeeId,
                EmployeeName = $"{updatedLeave.Employee.FirstName} {updatedLeave.Employee.LastName}",
                LeaveType = updatedLeave.LeaveType.LeaveTypeName,
                StartDate = updatedLeave.StartDate,
                EndDate = updatedLeave.EndDate,
                TotalDays = (updatedLeave.EndDate - updatedLeave.StartDate).Days + 1,
                Reason = updatedLeave.Reason,
                Status = updatedLeave.Status,
                ApprovalDate = updatedLeave.ApprovalDate
            };
        }

        public async Task<LeaveDto> RejectLeaveAsync(int leaveRequestId, RejectLeaveRequest request, CancellationToken cancellationToken = default)
        {
            var leave = await _leaveRepository.GetByIdAsync(leaveRequestId, cancellationToken);
            if (leave == null)
                throw new KeyNotFoundException($"Leave request with ID {leaveRequestId} not found");

            leave.Status = "Rejected";
            leave.ApprovalRemarks = request.RejectionRemarks;
            leave.ApprovalDate = DateTime.UtcNow;
            leave.UpdatedAt = DateTime.UtcNow;

            _leaveRepository.Update(leave);
            await _leaveRepository.SaveAsync(cancellationToken);

            var updatedLeave = await _context.LeaveRequests
                .Include(l => l.Employee)
                .Include(l => l.LeaveType)
                .FirstOrDefaultAsync(l => l.Id == leaveRequestId, cancellationToken);

            return new LeaveDto
            {
                LeaveRequestId = updatedLeave.Id,
                EmployeeId = updatedLeave.EmployeeId,
                EmployeeName = $"{updatedLeave.Employee.FirstName} {updatedLeave.Employee.LastName}",
                LeaveType = updatedLeave.LeaveType.LeaveTypeName,
                StartDate = updatedLeave.StartDate,
                EndDate = updatedLeave.EndDate,
                TotalDays = (updatedLeave.EndDate - updatedLeave.StartDate).Days + 1,
                Reason = updatedLeave.Reason,
                Status = updatedLeave.Status,
                ApprovalDate = updatedLeave.ApprovalDate
            };
        }

        #endregion

        #region Attendance Management

        public async Task<PaginatedResponse<AttendanceDto>> GetAttendanceAsync(int? employeeId = null, DateTime? fromDate = null, DateTime? toDate = null, int? branchId = null, int page = 1, int pageSize = 50, CancellationToken cancellationToken = default)
        {
            var query = _context.Attendance
                .Include(a => a.Employee)
                .AsQueryable();

            if (employeeId.HasValue)
                query = query.Where(a => a.EmployeeId == employeeId.Value);

            if (fromDate.HasValue)
                query = query.Where(a => a.AttendanceDate >= fromDate.Value);

            if (toDate.HasValue)
                query = query.Where(a => a.AttendanceDate <= toDate.Value);

            if (branchId.HasValue)
                query = query.Where(a => a.Employee.BranchId == branchId.Value);

            var totalRecords = await query.CountAsync(cancellationToken);
            var attendance = await query
                .OrderByDescending(a => a.AttendanceDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            var attendanceDtos = attendance.Select(a => new AttendanceDto
            {
                AttendanceId = a.Id,
                EmployeeId = a.EmployeeId,
                EmployeeName = $"{a.Employee.FirstName} {a.Employee.LastName}",
                AttendanceDate = a.AttendanceDate,
                CheckInTime = a.CheckInTime,
                CheckOutTime = a.CheckOutTime,
                Status = a.Status,
                WorkingHours = (decimal)(a.CheckOutTime.HasValue
                    ? (a.CheckOutTime.Value - a.CheckInTime).TotalHours
                    : 0)
            }).ToList();

            return new PaginatedResponse<AttendanceDto>
            {
                Data = attendanceDtos,
                Pagination = new PaginationInfo
                {
                    Page = page,
                    PageSize = pageSize,
                    TotalRecords = totalRecords,
                    TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize)
                }
            };
        }

        public async Task<AttendanceDto> RecordAttendanceAsync(RecordAttendanceRequest request, CancellationToken cancellationToken = default)
        {
            var attendance = new Attendance
            {
                EmployeeId = request.EmployeeId,
                AttendanceDate = request.AttendanceDate,
                CheckInTime = request.CheckInTime,
                CheckOutTime = request.CheckOutTime,
                Status = request.Status,
                CreatedAt = DateTime.UtcNow
            };

            await _attendanceRepository.AddAsync(attendance, cancellationToken);
            await _attendanceRepository.SaveAsync(cancellationToken);

            var employee = await _context.Employees.FirstOrDefaultAsync(e => e.Id == request.EmployeeId, cancellationToken);

            return new AttendanceDto
            {
                AttendanceId = attendance.Id,
                EmployeeId = attendance.EmployeeId,
                EmployeeName = $"{employee.FirstName} {employee.LastName}",
                AttendanceDate = attendance.AttendanceDate,
                CheckInTime = attendance.CheckInTime,
                CheckOutTime = attendance.CheckOutTime,
                Status = attendance.Status,
                WorkingHours = (decimal)(attendance.CheckOutTime.HasValue
                    ? (attendance.CheckOutTime.Value - attendance.CheckInTime).TotalHours
                    : 0)
            };
        }

        #endregion

        #region Salary Management

        public async Task<SalarySlipDto> GenerateSalarySlipAsync(int employeeId, string salaryMonth, CancellationToken cancellationToken = default)
        {
            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.Id == employeeId, cancellationToken);

            if (employee == null)
                throw new KeyNotFoundException($"Employee with ID {employeeId} not found");

            var salarySlip = new SalarySlip
            {
                EmployeeId = employeeId,
                SalaryMonth = DateTime.ParseExact(salaryMonth, "yyyy-MM", System.Globalization.CultureInfo.InvariantCulture),
                BasicSalary = 50000, // Mock data - should come from SalaryStructure
                TotalEarnings = 55000,
                TotalDeductions = 5000,
                NetSalary = 50000,
                Status = "Draft",
                CreatedAt = DateTime.UtcNow
            };

            await _salaryRepository.AddAsync(salarySlip, cancellationToken);
            await _salaryRepository.SaveAsync(cancellationToken);

            return new SalarySlipDto
            {
                SalarySlipId = salarySlip.Id,
                EmployeeId = salarySlip.EmployeeId,
                SalaryMonth = salarySlip.SalaryMonth,
                BasicSalary = salarySlip.BasicSalary,
                TotalEarnings = salarySlip.TotalEarnings,
                TotalDeductions = salarySlip.TotalDeductions,
                NetSalary = salarySlip.NetSalary,
                Status = salarySlip.Status
            };
        }

        public async Task<SalarySlipDto> GetSalarySlipAsync(int salarySlipId, CancellationToken cancellationToken = default)
        {
            var salarySlip = await _salaryRepository.GetByIdAsync(salarySlipId, cancellationToken);
            if (salarySlip == null)
                throw new KeyNotFoundException($"Salary slip with ID {salarySlipId} not found");

            return new SalarySlipDto
            {
                SalarySlipId = salarySlip.Id,
                EmployeeId = salarySlip.EmployeeId,
                SalaryMonth = salarySlip.SalaryMonth,
                BasicSalary = salarySlip.BasicSalary,
                TotalEarnings = salarySlip.TotalEarnings,
                TotalDeductions = salarySlip.TotalDeductions,
                NetSalary = salarySlip.NetSalary,
                Status = salarySlip.Status
            };
        }

        #endregion

        #region KPI Management

        public async Task<EmployeeKPIResponse> GetEmployeeKPIAsync(int employeeId, CancellationToken cancellationToken = default)
        {
            var kpis = await _context.EmployeeKPIs
                .Include(k => k.KPI)
                .Where(k => k.EmployeeId == employeeId)
                .ToListAsync(cancellationToken);

            return new EmployeeKPIResponse
            {
                EmployeeId = employeeId,
                KPIs = kpis.Select(k => new KPIDto
                {
                    KPIId = k.KPI.Id,
                    KPIName = k.KPI.KPIName,
                    TargetValue = k.TargetValue,
                    AchievedValue = k.AchievedValue,
                    Status = k.Status
                }).ToList()
            };
        }

        #endregion

        #region Helper Methods

        private EmployeeDto MapToEmployeeDto(Employee employee)
        {
            return new EmployeeDto
            {
                EmployeeId = employee.Id,
                EmployeeCode = employee.EmployeeCode,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                Email = employee.Email,
                PhoneNumber = employee.PhoneNumber,
                DateOfBirth = employee.DateOfBirth,
                Gender = employee.Gender,
                BranchId = employee.BranchId,
                BranchName = employee.Branch?.BranchName,
                DepartmentId = employee.DepartmentId,
                DepartmentName = employee.Department?.DepartmentName,
                DesignationId = employee.DesignationId,
                DesignationName = employee.Designation?.DesignationName,
                EmploymentType = employee.EmploymentType,
                JoiningDate = employee.JoiningDate,
                ReportingManagerId = employee.ReportingManagerId,
                Status = employee.Status
            };
        }

        private EmployeeDetailsDto MapToEmployeeDetailsDto(Employee employee)
        {
            return new EmployeeDetailsDto
            {
                EmployeeId = employee.Id
            };
        }

        #endregion
    }
}
