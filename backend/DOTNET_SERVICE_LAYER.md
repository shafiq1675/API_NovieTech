# .NET Core Service Layer Architecture

## Project Structure

```
NovieTech.API/
├── src/
│   ├── API/
│   │   ├── Controllers/
│   │   │   ├── AuthController.cs
│   │   │   ├── HRM/
│   │   │   │   ├── EmployeeController.cs
│   │   │   │   ├── LeaveController.cs
│   │   │   │   ├── AttendanceController.cs
│   │   │   │   ├── SalaryController.cs
│   │   │   │   └── KPIController.cs
│   │   │   ├── Inventory/
│   │   │   │   ├── ProductController.cs
│   │   │   │   ├── StockController.cs
│   │   │   │   ├── CategoryController.cs
│   │   │   │   └── StockReportController.cs
│   │   │   ├── Sales/
│   │   │   │   ├── SalesOrderController.cs
│   │   │   │   ├── InvoiceController.cs
│   │   │   │   ├── PaymentController.cs
│   │   │   │   └── CollectionController.cs
│   │   │   ├── Customer/
│   │   │   │   └── CustomerController.cs
│   │   │   ├── Accounting/
│   │   │   │   ├── VoucherController.cs
│   │   │   │   ├── LedgerController.cs
│   │   │   │   └── ReportController.cs
│   │   │   ├── UserManagement/
│   │   │   │   ├── UserController.cs
│   │   │   │   ├── RoleController.cs
│   │   │   │   └── PermissionController.cs
│   │   │   └── DashboardController.cs
│   │   │
│   │   ├── Middleware/
│   │   │   ├── ExceptionHandlingMiddleware.cs
│   │   │   ├── AuthenticationMiddleware.cs
│   │   │   ├── RequestLoggingMiddleware.cs
│   │   │   └── RateLimitingMiddleware.cs
│   │   │
│   │   ├── Filters/
│   │   │   ├── RoleAuthorizationFilter.cs
│   │   │   ├── PermissionAuthorizationFilter.cs
│   │   │   ├── DataScopeFilter.cs
│   │   │   └── ValidationFilter.cs
│   │   │
│   │   ├── Startup.cs
│   │   ├── appsettings.json
│   │   ├── appsettings.Development.json
│   │   └── Program.cs
│   │
│   ├── Core/
│   │   ├── Entities/
│   │   │   ├── User.cs
│   │   │   ├── Role.cs
│   │   │   ├── Employee.cs
│   │   │   ├── Product.cs
│   │   │   ├── Stock.cs
│   │   │   ├── SalesOrder.cs
│   │   │   ├── Invoice.cs
│   │   │   ├── Customer.cs
│   │   │   ├── Ledger.cs
│   │   │   ├── Voucher.cs
│   │   │   └── [Other Entities]
│   │   │
│   │   ├── Interfaces/
│   │   │   ├── IHRService.cs
│   │   │   ├── IInventoryService.cs
│   │   │   ├── ISalesService.cs
│   │   │   ├── ICustomerService.cs
│   │   │   ├── IAccountingService.cs
│   │   │   ├── IUserService.cs
│   │   │   ├── IAuthService.cs
│   │   │   └── IRepository.cs
│   │   │
│   │   ├── Models/
│   │   │   ├── Requests/
│   │   │   │   ├── CreateEmployeeRequest.cs
│   │   │   │   ├── CreateInvoiceRequest.cs
│   │   │   │   └── [Other Request DTOs]
│   │   │   │
│   │   │   ├── Responses/
│   │   │   │   ├── EmployeeResponse.cs
│   │   │   │   ├── InvoiceResponse.cs
│   │   │   │   ├── ApiResponse.cs
│   │   │   │   └── [Other Response DTOs]
│   │   │   │
│   │   │   └── ViewModels/
│   │   │       ├── DashboardViewModel.cs
│   │   │       └── [Other ViewModels]
│   │   │
│   │   ├── Exceptions/
│   │   │   ├── BusinessException.cs
│   │   │   ├── ValidationException.cs
│   │   │   ├── AuthorizationException.cs
│   │   │   └── NotFoundException.cs
│   │   │
│   │   ├── Constants/
│   │   │   ├── PermissionConstants.cs
│   │   │   ├── RoleConstants.cs
│   │   │   ├── ErrorCodes.cs
│   │   │   └── SystemConstants.cs
│   │   │
│   │   └── Extensions/
│   │       ├── EnumerableExtensions.cs
│   │       ├── DateExtensions.cs
│   │       ├── StringExtensions.cs
│   │       └── DecimalExtensions.cs
│   │
│   ├── Infrastructure/
│   │   ├── Data/
│   │   │   ├── AppDbContext.cs
│   │   │   ├── DbContextOptions.cs
│   │   │   ├── Migrations/
│   │   │   │   ├── [Migration Files]
│   │   │   │   └── AppDbContextModelSnapshot.cs
│   │   │   │
│   │   │   └── Configurations/
│   │   │       ├── UserConfiguration.cs
│   │   │       ├── EmployeeConfiguration.cs
│   │   │       ├── ProductConfiguration.cs
│   │   │       ├── StockConfiguration.cs
│   │   │       ├── InvoiceConfiguration.cs
│   │   │       └── [Other Configurations]
│   │   │
│   │   ├── Services/
│   │   │   ├── HRM/
│   │   │   │   ├── EmployeeService.cs
│   │   │   │   ├── LeaveService.cs
│   │   │   │   ├── AttendanceService.cs
│   │   │   │   ├── SalaryService.cs
│   │   │   │   └── KPIService.cs
│   │   │   │
│   │   │   ├── Inventory/
│   │   │   │   ├── ProductService.cs
│   │   │   │   ├── StockService.cs
│   │   │   │   ├── CategoryService.cs
│   │   │   │   └── StockReportService.cs
│   │   │   │
│   │   │   ├── Sales/
│   │   │   │   ├── SalesOrderService.cs
│   │   │   │   ├── InvoiceService.cs
│   │   │   │   ├── PaymentService.cs
│   │   │   │   └── CollectionService.cs
│   │   │   │
│   │   │   ├── Customer/
│   │   │   │   └── CustomerService.cs
│   │   │   │
│   │   │   ├── Accounting/
│   │   │   │   ├── VoucherService.cs
│   │   │   │   ├── LedgerService.cs
│   │   │   │   └── AccountingReportService.cs
│   │   │   │
│   │   │   ├── Common/
│   │   │   │   ├── DateHelperService.cs
│   │   │   │   ├── TaxCalculationService.cs
│   │   │   │   ├── NotificationService.cs
│   │   │   │   ├── ReportService.cs
│   │   │   │   ├── StorageService.cs
│   │   │   │   └── EmailService.cs
│   │   │   │
│   │   │   ├── Security/
│   │   │   │   ├── AuthService.cs
│   │   │   │   ├── TokenService.cs
│   │   │   │   ├── EncryptionService.cs
│   │   │   │   └── PermissionService.cs
│   │   │   │
│   │   │   └── User/
│   │   │       ├── UserService.cs
│   │   │       └── RoleService.cs
│   │   │
│   │   ├── Repositories/
│   │   │   ├── GenericRepository.cs
│   │   │   ├── HRM/
│   │   │   │   ├── EmployeeRepository.cs
│   │   │   │   ├── LeaveRepository.cs
│   │   │   │   └── [Other Repositories]
│   │   │   │
│   │   │   ├── Inventory/
│   │   │   │   ├── ProductRepository.cs
│   │   │   │   ├── StockRepository.cs
│   │   │   │   └── [Other Repositories]
│   │   │   │
│   │   │   └── [Other Module Repositories]
│   │   │
│   │   ├── BackgroundJobs/
│   │   │   ├── PayrollProcessingJob.cs
│   │   │   ├── LowStockAlertJob.cs
│   │   │   ├── LeaveAccrualJob.cs
│   │   │   └── ReportGenerationJob.cs
│   │   │
│   │   └── Cache/
│   │       ├── CacheService.cs
│   │       └── CacheKeys.cs
│   │
│   └── Application/
│       ├── MappingProfiles/
│       │   ├── HRMProfile.cs
│       │   ├── InventoryProfile.cs
│       │   ├── SalesProfile.cs
│       │   └── [Other Profiles]
│       │
│       ├── Validators/
│       │   ├── CreateEmployeeValidator.cs
│       │   ├── CreateInvoiceValidator.cs
│       │   └── [Other Validators]
│       │
│       └── Pipelines/
│           ├── LoggingPipeline.cs
│           └── ValidationPipeline.cs
│
└── tests/
    ├── Unit/
    │   ├── Services/
    │   ├── Repositories/
    │   └── Validators/
    │
    └── Integration/
        ├── API/
        └── Database/
```

---

## Core Service Interfaces

### IHRService
```csharp
public interface IHRService
{
    // Employee Management
    Task<EmployeeResponse> CreateEmployeeAsync(CreateEmployeeRequest request, CancellationToken cancellationToken);
    Task<EmployeeResponse> GetEmployeeAsync(int employeeId, CancellationToken cancellationToken);
    Task<PaginatedResponse<EmployeeResponse>> GetEmployeesAsync(int branchId, int pageNumber, int pageSize, CancellationToken cancellationToken);
    Task<EmployeeResponse> UpdateEmployeeAsync(int employeeId, UpdateEmployeeRequest request, CancellationToken cancellationToken);
    Task<bool> DeleteEmployeeAsync(int employeeId, CancellationToken cancellationToken);

    // Family Information
    Task<FamilyInformationResponse> GetEmployeeFamilyAsync(int employeeId, CancellationToken cancellationToken);
    Task<FamilyInformationResponse> UpdateEmployeeFamilyAsync(int employeeId, UpdateFamilyRequest request, CancellationToken cancellationToken);

    // Education History
    Task<EducationHistoryResponse> GetEmployeeEducationAsync(int employeeId, CancellationToken cancellationToken);
    Task<EducationHistoryResponse> AddEducationAsync(int employeeId, AddEducationRequest request, CancellationToken cancellationToken);

    // Leave Management
    Task<LeaveRequestResponse> RequestLeaveAsync(CreateLeaveRequest request, CancellationToken cancellationToken);
    Task<PaginatedResponse<LeaveRequestResponse>> GetLeaveRequestsAsync(int employeeId, string status, CancellationToken cancellationToken);
    Task<LeaveRequestResponse> ApproveLeaveAsync(int leaveRequestId, ApproveLeaveRequest request, CancellationToken cancellationToken);
    Task<LeaveRequestResponse> RejectLeaveAsync(int leaveRequestId, RejectLeaveRequest request, CancellationToken cancellationToken);
    Task<LeaveBalanceResponse> GetLeaveBalanceAsync(int employeeId, CancellationToken cancellationToken);

    // Attendance
    Task<AttendanceResponse> RecordAttendanceAsync(CreateAttendanceRequest request, CancellationToken cancellationToken);
    Task<PaginatedResponse<AttendanceResponse>> GetAttendanceAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken);

    // Salary & Payroll
    Task<SalarySlipResponse> GenerateSalarySlipAsync(int employeeId, string salaryMonth, CancellationToken cancellationToken);
    Task<SalarySlipResponse> GetSalarySlipAsync(int salarySlipId, CancellationToken cancellationToken);
    Task<decimal> ProcessPayrollAsync(string salaryMonth, CancellationToken cancellationToken);

    // Loan Management
    Task<EmployeeLoanResponse> RequestLoanAsync(CreateLoanRequest request, CancellationToken cancellationToken);
    Task<EmployeeLoanResponse> ApproveLoanAsync(int loanId, ApproveLoanRequest request, CancellationToken cancellationToken);
    Task<decimal> CalculateLoanEMIAsync(int loanId, CancellationToken cancellationToken);

    // PF & Gratuity
    Task<ProvidentFundResponse> GetPFBalanceAsync(int employeeId, CancellationToken cancellationToken);
    Task<GratuityFundResponse> CalculateGratuityAsync(int employeeId, CancellationToken cancellationToken);

    // KPI Management
    Task<EmployeeKPIResponse> CreateKPIAsync(CreateKPIRequest request, CancellationToken cancellationToken);
    Task<PaginatedResponse<EmployeeKPIResponse>> GetEmployeeKPIAsync(int employeeId, CancellationToken cancellationToken);
    Task<EmployeeKPIResponse> UpdateKPIAsync(int kpiId, UpdateKPIRequest request, CancellationToken cancellationToken);
}
```

### IInventoryService
```csharp
public interface IInventoryService
{
    // Product Management
    Task<ProductResponse> CreateProductAsync(CreateProductRequest request, CancellationToken cancellationToken);
    Task<ProductResponse> GetProductAsync(int productId, CancellationToken cancellationToken);
    Task<PaginatedResponse<ProductResponse>> GetProductsAsync(ProductFilterRequest filter, CancellationToken cancellationToken);
    Task<ProductResponse> UpdateProductAsync(int productId, UpdateProductRequest request, CancellationToken cancellationToken);
    Task<bool> DeleteProductAsync(int productId, CancellationToken cancellationToken);

    // Stock Management
    Task<StockInfoResponse> GetStockAsync(int productId, int branchId, CancellationToken cancellationToken);
    Task<DepotStockResponse> GetDepotStockAsync(int productId, int depotId, CancellationToken cancellationToken);
    Task<NationalStockResponse> GetNationalStockAsync(int productId, CancellationToken cancellationToken);
    Task<StockAdjustmentResponse> AdjustStockAsync(AdjustStockRequest request, CancellationToken cancellationToken);
    Task<StockTransferResponse> TransferStockAsync(TransferStockRequest request, CancellationToken cancellationToken);

    // Category & Brand Management
    Task<CategoryResponse> CreateCategoryAsync(CreateCategoryRequest request, CancellationToken cancellationToken);
    Task<BrandResponse> CreateBrandAsync(CreateBrandRequest request, CancellationToken cancellationToken);
    Task<PaginatedResponse<CategoryResponse>> GetCategoriesAsync(CancellationToken cancellationToken);
    Task<PaginatedResponse<BrandResponse>> GetBrandsAsync(CancellationToken cancellationToken);

    // Reports
    Task<StockReportResponse> GetStockReportAsync(StockReportFilterRequest filter, CancellationToken cancellationToken);
    Task<LowStockReportResponse> GetLowStockReportAsync(int branchId, CancellationToken cancellationToken);
    Task<OutOfStockReportResponse> GetOutOfStockReportAsync(int branchId, CancellationToken cancellationToken);
    Task<MovementAnalysisResponse> GetMovementAnalysisAsync(int branchId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken);
}
```

### ISalesService
```csharp
public interface ISalesService
{
    // Sales Order Management
    Task<SalesOrderResponse> CreateSalesOrderAsync(CreateSalesOrderRequest request, CancellationToken cancellationToken);
    Task<SalesOrderResponse> GetSalesOrderAsync(int orderId, CancellationToken cancellationToken);
    Task<PaginatedResponse<SalesOrderResponse>> GetSalesOrdersAsync(SalesOrderFilterRequest filter, CancellationToken cancellationToken);
    Task<SalesOrderResponse> UpdateSalesOrderAsync(int orderId, UpdateSalesOrderRequest request, CancellationToken cancellationToken);
    Task<bool> CancelSalesOrderAsync(int orderId, CancellationToken cancellationToken);

    // Invoice Management
    Task<InvoiceResponse> CreateInvoiceAsync(CreateInvoiceRequest request, CancellationToken cancellationToken);
    Task<InvoiceResponse> GetInvoiceAsync(int invoiceId, CancellationToken cancellationToken);
    Task<PaginatedResponse<InvoiceResponse>> GetInvoicesAsync(InvoiceFilterRequest filter, CancellationToken cancellationToken);
    Task<InvoiceResponse> UpdateInvoiceAsync(int invoiceId, UpdateInvoiceRequest request, CancellationToken cancellationToken);
    Task<bool> CancelInvoiceAsync(int invoiceId, CancellationToken cancellationToken);

    // Payment Processing
    Task<PaymentResponse> ProcessPaymentAsync(ProcessPaymentRequest request, CancellationToken cancellationToken);
    Task<PaginatedResponse<PaymentResponse>> GetPaymentsAsync(int invoiceId, CancellationToken cancellationToken);

    // Collection Management
    Task<CollectionResponse> RecordCollectionAsync(RecordCollectionRequest request, CancellationToken cancellationToken);
    Task<PaginatedResponse<CollectionResponse>> GetCollectionsAsync(int customerId, CancellationToken cancellationToken);
    Task<PendingCollectionReportResponse> GetPendingCollectionsAsync(int branchId, CancellationToken cancellationToken);

    // Reports
    Task<SalesReportResponse> GetSalesReportAsync(SalesReportFilterRequest filter, CancellationToken cancellationToken);
    Task<byte[]> ExportSalesReportAsync(SalesReportFilterRequest filter, CancellationToken cancellationToken);
}
```

### IAccountingService
```csharp
public interface IAccountingService
{
    // Voucher Management
    Task<VoucherResponse> CreateVoucherAsync(CreateVoucherRequest request, CancellationToken cancellationToken);
    Task<VoucherResponse> GetVoucherAsync(int voucherId, CancellationToken cancellationToken);
    Task<PaginatedResponse<VoucherResponse>> GetVouchersAsync(VoucherFilterRequest filter, CancellationToken cancellationToken);
    Task<bool> PostVoucherAsync(int voucherId, CancellationToken cancellationToken);
    Task<bool> ReverseVoucherAsync(int voucherId, CancellationToken cancellationToken);

    // Ledger Management
    Task<LedgerResponse> CreateLedgerAsync(CreateLedgerRequest request, CancellationToken cancellationToken);
    Task<LedgerResponse> GetLedgerAsync(int ledgerId, CancellationToken cancellationToken);
    Task<PaginatedResponse<LedgerResponse>> GetLedgersAsync(LedgerFilterRequest filter, CancellationToken cancellationToken);
    Task<LedgerBalanceResponse> GetLedgerBalanceAsync(int ledgerId, DateTime asOfDate, CancellationToken cancellationToken);

    // Financial Reports
    Task<TrialBalanceResponse> GetTrialBalanceAsync(DateTime asOfDate, int? branchId, CancellationToken cancellationToken);
    Task<LedgerStatementResponse> GetLedgerStatementAsync(int ledgerId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken);
    Task<IncomeStatementResponse> GetIncomeStatementAsync(DateTime startDate, DateTime endDate, int? branchId, CancellationToken cancellationToken);
    Task<BalanceSheetResponse> GetBalanceSheetAsync(DateTime asOfDate, int? branchId, CancellationToken cancellationToken);
}
```

---

## Generic Repository Pattern

```csharp
// Infrastructure/Repositories/GenericRepository.cs
public class GenericRepository<T> : IRepository<T> where T : class
{
    protected readonly AppDbContext _context;
    protected readonly ILogger<GenericRepository<T>> _logger;

    public GenericRepository(AppDbContext context, ILogger<GenericRepository<T>> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Get entity by ID with optimistic loading
    /// </summary>
    public virtual async Task<T> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            return await _context.Set<T>().FindAsync(new object[] { id }, cancellationToken: cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving entity by ID: {Id}", id);
            throw;
        }
    }

    /// <summary>
    /// Get all entities with soft-delete filtering
    /// </summary>
    public virtual async Task<List<T>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<T>()
            .Where(e => EF.Property<bool>(e, "IsDeleted") == false)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Add entity to repository
    /// </summary>
    public virtual async Task AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        await _context.Set<T>().AddAsync(entity, cancellationToken);
    }

    /// <summary>
    /// Bulk add entities
    /// </summary>
    public virtual async Task AddRangeAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default)
    {
        await _context.Set<T>().AddRangeAsync(entities, cancellationToken);
    }

    /// <summary>
    /// Update entity
    /// </summary>
    public virtual void Update(T entity)
    {
        _context.Set<T>().Update(entity);
    }

    /// <summary>
    /// Soft delete entity
    /// </summary>
    public virtual void Delete(T entity)
    {
        var property = entity.GetType().GetProperty("IsDeleted");
        if (property != null)
        {
            property.SetValue(entity, true);
            Update(entity);
        }
        else
        {
            _context.Set<T>().Remove(entity);
        }
    }

    /// <summary>
    /// Save changes to database
    /// </summary>
    public virtual async Task SaveAsync(CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Paginated query with dynamic filtering
    /// </summary>
    public virtual async Task<PaginatedResponse<T>> GetPaginatedAsync(
        IQueryable<T> query,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var totalRecords = await query.CountAsync(cancellationToken);
        var data = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PaginatedResponse<T>
        {
            Data = data,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize)
        };
    }
}
```

---

## Service Implementation Example

```csharp
// Infrastructure/Services/HRM/EmployeeService.cs
public class EmployeeService : IHRService
{
    private readonly IRepository<Employee> _employeeRepository;
    private readonly IRepository<EmployeeFamily> _familyRepository;
    private readonly IRepository<EmployeeEducation> _educationRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<EmployeeService> _logger;
    private readonly IPermissionService _permissionService;
    private readonly DateHelperService _dateHelper;

    public EmployeeService(
        IRepository<Employee> employeeRepository,
        IRepository<EmployeeFamily> familyRepository,
        IRepository<EmployeeEducation> educationRepository,
        IMapper mapper,
        ILogger<EmployeeService> logger,
        IPermissionService permissionService,
        DateHelperService dateHelper)
    {
        _employeeRepository = employeeRepository;
        _familyRepository = familyRepository;
        _educationRepository = educationRepository;
        _mapper = mapper;
        _logger = logger;
        _permissionService = permissionService;
        _dateHelper = dateHelper;
    }

    public async Task<EmployeeResponse> CreateEmployeeAsync(
        CreateEmployeeRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            // Validate request
            if (request == null)
                throw new ValidationException("Employee request cannot be null");

            // Check authorization
            var hasPermission = await _permissionService.HasPermissionAsync("HRM.Employee.Create", cancellationToken);
            if (!hasPermission)
                throw new AuthorizationException("User does not have permission to create employee");

            // Map request to entity
            var employee = _mapper.Map<Employee>(request);
            employee.CreatedAt = DateTime.UtcNow;

            // Add to repository
            await _employeeRepository.AddAsync(employee, cancellationToken);
            await _employeeRepository.SaveAsync(cancellationToken);

            _logger.LogInformation("Employee created: {EmployeeCode}", employee.EmployeeCode);

            // Map back to response
            return _mapper.Map<EmployeeResponse>(employee);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating employee");
            throw;
        }
    }

    public async Task<PaginatedResponse<EmployeeResponse>> GetEmployeesAsync(
        int branchId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
    {
        try
        {
            var query = _employeeRepository
                .GetQuery()
                .Where(e => e.BranchId == branchId)
                .OrderBy(e => e.FirstName)
                .AsNoTracking();

            var result = await _employeeRepository.GetPaginatedAsync(
                query,
                pageNumber,
                pageSize,
                cancellationToken);

            var response = new PaginatedResponse<EmployeeResponse>
            {
                Data = _mapper.Map<List<EmployeeResponse>>(result.Data),
                PageNumber = result.PageNumber,
                PageSize = result.PageSize,
                TotalRecords = result.TotalRecords,
                TotalPages = result.TotalPages
            };

            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving employees for branch: {BranchId}", branchId);
            throw;
        }
    }

    public async Task<LeaveBalanceResponse> GetLeaveBalanceAsync(
        int employeeId,
        CancellationToken cancellationToken)
    {
        try
        {
            var employee = await _employeeRepository.GetByIdAsync(employeeId, cancellationToken);
            if (employee == null)
                throw new NotFoundException($"Employee with ID {employeeId} not found");

            var currentYear = DateTime.UtcNow.Year;
            var leaveRequests = await _leaveRepository
                .GetQuery()
                .Where(l => l.EmployeeId == employeeId
                    && l.CreatedAt.Year == currentYear
                    && l.Status == LeaveStatus.Approved)
                .SumAsync(l => l.TotalDays, cancellationToken);

            var totalLeaves = 20; // From leave type setup
            var usedLeaves = leaveRequests;
            var balanceLeaves = totalLeaves - usedLeaves;

            return new LeaveBalanceResponse
            {
                EmployeeId = employeeId,
                Year = currentYear,
                TotalLeaves = totalLeaves,
                UsedLeaves = usedLeaves,
                BalanceLeaves = balanceLeaves
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calculating leave balance for employee: {EmployeeId}", employeeId);
            throw;
        }
    }
}
```

---

## DateTime Helper Service

```csharp
// Infrastructure/Services/Common/DateHelperService.cs
public class DateHelperService
{
    private readonly IConfiguration _config;
    private readonly ILogger<DateHelperService> _logger;
    private string _timezone;

    public DateHelperService(IConfiguration config, ILogger<DateHelperService> logger)
    {
        _config = config;
        _logger = logger;
        _timezone = _config["System:Timezone"] ?? "Asia/Kolkata";
    }

    /// <summary>
    /// Convert UTC date to local timezone
    /// </summary>
    public DateTime ToLocalDateTime(DateTime utcDate)
    {
        if (utcDate.Kind != DateTimeKind.Utc)
            utcDate = DateTime.SpecifyKind(utcDate, DateTimeKind.Utc);

        TimeZoneInfo tzi = TimeZoneInfo.FindSystemTimeZoneById(_timezone);
        return TimeZoneInfo.ConvertTime(utcDate, tzi);
    }

    /// <summary>
    /// Convert local date to UTC
    /// </summary>
    public DateTime ToUTCDateTime(DateTime localDate)
    {
        TimeZoneInfo tzi = TimeZoneInfo.FindSystemTimeZoneById(_timezone);
        DateTime unspecifiedDate = DateTime.SpecifyKind(localDate, DateTimeKind.Unspecified);
        return TimeZoneInfo.ConvertTimeToUtc(unspecifiedDate, tzi);
    }

    /// <summary>
    /// Calculate working days (excluding weekends)
    /// </summary>
    public int GetWorkingDays(DateTime startDate, DateTime endDate)
    {
        int workingDays = 0;
        DateTime current = startDate;

        while (current <= endDate)
        {
            if (current.DayOfWeek != DayOfWeek.Saturday && current.DayOfWeek != DayOfWeek.Sunday)
                workingDays++;

            current = current.AddDays(1);
        }

        return workingDays;
    }

    /// <summary>
    /// Get current financial year (April - March)
    /// </summary>
    public string GetFinancialYear(DateTime date)
    {
        int year = date.Year;
        if (date.Month >= 4)
            return $"{year}-{year + 1}";
        else
            return $"{year - 1}-{year}";
    }

    /// <summary>
    /// Format date with locale awareness
    /// </summary>
    public string FormatDate(DateTime date, string format = "dd-MMM-yyyy")
    {
        CultureInfo culture = new CultureInfo("en-IN");
        return date.ToString(format, culture);
    }

    /// <summary>
    /// Get first day of month
    /// </summary>
    public DateTime GetFirstDayOfMonth(DateTime date)
    {
        return new DateTime(date.Year, date.Month, 1);
    }

    /// <summary>
    /// Get last day of month
    /// </summary>
    public DateTime GetLastDayOfMonth(DateTime date)
    {
        return new DateTime(date.Year, date.Month, DateTime.DaysInMonth(date.Year, date.Month));
    }
}
```

---

## Dependency Injection Configuration

```csharp
// Startup.cs
public void ConfigureServices(IServiceCollection services)
{
    // Database
    services.AddDbContext<AppDbContext>(options =>
        options.UseSqlServer(_configuration.GetConnectionString("DefaultConnection")));

    // Repositories
    services.AddScoped(typeof(IRepository<>), typeof(GenericRepository<>));

    // Services - HRM
    services.AddScoped<IHRService, EmployeeService>();
    services.AddScoped<LeaveService>();
    services.AddScoped<SalaryService>();
    services.AddScoped<KPIService>();

    // Services - Inventory
    services.AddScoped<IInventoryService, ProductService>();
    services.AddScoped<StockService>();

    // Services - Sales
    services.AddScoped<ISalesService, SalesOrderService>();
    services.AddScoped<InvoiceService>();
    services.AddScoped<PaymentService>();

    // Services - Accounting
    services.AddScoped<IAccountingService, VoucherService>();
    services.AddScoped<LedgerService>();

    // Common Services
    services.AddScoped<DateHelperService>();
    services.AddScoped<TaxCalculationService>();
    services.AddScoped<NotificationService>();
    services.AddScoped<IPermissionService, PermissionService>();
    services.AddScoped<AuthService>();

    // Logging
    services.AddLogging(config =>
    {
        config.AddConsole();
        config.AddDebug();
    });

    // AutoMapper
    services.AddAutoMapper(typeof(Startup).Assembly);

    // Caching
    services.AddStackExchangeRedisCache(options =>
    {
        options.Configuration = _configuration.GetConnectionString("Redis");
    });

    // Authentication
    services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = _configuration["Jwt:Issuer"],
                ValidAudience = _configuration["Jwt:Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(_configuration["Jwt:SecretKey"]))
            };
        });

    // Controllers & API
    services.AddControllers()
        .AddFluentValidation();
}
```

