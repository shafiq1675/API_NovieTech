# Database Schema Design

## Schema Overview

The database uses a normalized relational design with clear separation between different functional domains. All tables include audit fields (CreatedAt, UpdatedAt, IsDeleted) for soft-delete support and audit trails.

## Core Database Structure

```
ORGANIZATIONAL HIERARCHY
├── Zone
│   └── Region
│       └── Depot
│           └── Branch/Area
│
PRIMARY ENTITIES
├── Organization (Company-level configuration)
├── User (Authentication & Authorization)
├── Role (RBAC definitions)
├── UserRole (User-Role Mapping)
│
MODULE-SPECIFIC SCHEMAS
├── HRM Schema
├── Inventory Schema
├── Sales Schema
├── Customer Schema
├── Accounting Schema
└── Settings & Configuration
```

## 1. ORGANIZATIONAL HIERARCHY SCHEMA

### Zone Table
```sql
CREATE TABLE [dbo].[Zone] (
    [ZoneId] INT PRIMARY KEY IDENTITY(1,1),
    [ZoneName] NVARCHAR(255) NOT NULL UNIQUE,
    [ZoneCode] NVARCHAR(50) NOT NULL UNIQUE,
    [Description] NVARCHAR(MAX),
    [Status] VARCHAR(20) DEFAULT 'Active', -- Active, Inactive
    [CreatedAt] DATETIME DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME,
    [CreatedBy] INT,
    [UpdatedBy] INT,
    [IsDeleted] BIT DEFAULT 0,
    FOREIGN KEY ([CreatedBy]) REFERENCES [User]([UserId]),
    FOREIGN KEY ([UpdatedBy]) REFERENCES [User]([UserId])
);
CREATE INDEX [IX_Zone_Status] ON [Zone]([Status]) WHERE [IsDeleted] = 0;
```

### Region Table
```sql
CREATE TABLE [dbo].[Region] (
    [RegionId] INT PRIMARY KEY IDENTITY(1,1),
    [RegionName] NVARCHAR(255) NOT NULL,
    [RegionCode] NVARCHAR(50) NOT NULL,
    [ZoneId] INT NOT NULL,
    [Description] NVARCHAR(MAX),
    [Status] VARCHAR(20) DEFAULT 'Active',
    [CreatedAt] DATETIME DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME,
    [CreatedBy] INT,
    [UpdatedBy] INT,
    [IsDeleted] BIT DEFAULT 0,
    FOREIGN KEY ([ZoneId]) REFERENCES [Zone]([ZoneId]),
    FOREIGN KEY ([CreatedBy]) REFERENCES [User]([UserId]),
    FOREIGN KEY ([UpdatedBy]) REFERENCES [User]([UserId]),
    UNIQUE ([RegionCode], [ZoneId])
);
CREATE INDEX [IX_Region_ZoneId] ON [Region]([ZoneId]) WHERE [IsDeleted] = 0;
```

### Depot Table
```sql
CREATE TABLE [dbo].[Depot] (
    [DepotId] INT PRIMARY KEY IDENTITY(1,1),
    [DepotName] NVARCHAR(255) NOT NULL,
    [DepotCode] NVARCHAR(50) NOT NULL UNIQUE,
    [RegionId] INT NOT NULL,
    [Address] NVARCHAR(MAX),
    [ContactPerson] NVARCHAR(255),
    [PhoneNumber] NVARCHAR(20),
    [Status] VARCHAR(20) DEFAULT 'Active',
    [CreatedAt] DATETIME DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME,
    [CreatedBy] INT,
    [UpdatedBy] INT,
    [IsDeleted] BIT DEFAULT 0,
    FOREIGN KEY ([RegionId]) REFERENCES [Region]([RegionId]),
    FOREIGN KEY ([CreatedBy]) REFERENCES [User]([UserId]),
    FOREIGN KEY ([UpdatedBy]) REFERENCES [User]([UserId])
);
CREATE INDEX [IX_Depot_RegionId] ON [Depot]([RegionId]) WHERE [IsDeleted] = 0;
```

### Branch/Area Table
```sql
CREATE TABLE [dbo].[Branch] (
    [BranchId] INT PRIMARY KEY IDENTITY(1,1),
    [BranchName] NVARCHAR(255) NOT NULL,
    [BranchCode] NVARCHAR(50) NOT NULL UNIQUE,
    [DepotId] INT NOT NULL,
    [BranchType] VARCHAR(50), -- 'Retail', 'Warehouse', 'Service Center'
    [Address] NVARCHAR(MAX),
    [PhoneNumber] NVARCHAR(20),
    [ManagerId] INT,
    [Status] VARCHAR(20) DEFAULT 'Active',
    [CreatedAt] DATETIME DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME,
    [CreatedBy] INT,
    [UpdatedBy] INT,
    [IsDeleted] BIT DEFAULT 0,
    FOREIGN KEY ([DepotId]) REFERENCES [Depot]([DepotId]),
    FOREIGN KEY ([ManagerId]) REFERENCES [Employee]([EmployeeId]),
    FOREIGN KEY ([CreatedBy]) REFERENCES [User]([UserId]),
    FOREIGN KEY ([UpdatedBy]) REFERENCES [User]([UserId])
);
CREATE INDEX [IX_Branch_DepotId] ON [Branch]([DepotId]) WHERE [IsDeleted] = 0;
```

---

## 2. USER MANAGEMENT SCHEMA

### User Table
```sql
CREATE TABLE [dbo].[User] (
    [UserId] INT PRIMARY KEY IDENTITY(1,1),
    [Username] NVARCHAR(255) NOT NULL UNIQUE,
    [Email] NVARCHAR(255) NOT NULL UNIQUE,
    [PasswordHash] NVARCHAR(MAX) NOT NULL,
    [FirstName] NVARCHAR(255) NOT NULL,
    [LastName] NVARCHAR(255),
    [EmployeeId] INT,
    [BranchId] INT,
    [Status] VARCHAR(20) DEFAULT 'Active', -- Active, Inactive, Suspended
    [LastLoginAt] DATETIME,
    [PasswordChangedAt] DATETIME,
    [FailedLoginAttempts] INT DEFAULT 0,
    [LockedUntil] DATETIME,
    [TwoFactorEnabled] BIT DEFAULT 0,
    [CreatedAt] DATETIME DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME,
    [CreatedBy] INT,
    [UpdatedBy] INT,
    [IsDeleted] BIT DEFAULT 0,
    FOREIGN KEY ([EmployeeId]) REFERENCES [Employee]([EmployeeId]),
    FOREIGN KEY ([BranchId]) REFERENCES [Branch]([BranchId]),
    FOREIGN KEY ([CreatedBy]) REFERENCES [User]([UserId]),
    FOREIGN KEY ([UpdatedBy]) REFERENCES [User]([UserId])
);
CREATE INDEX [IX_User_Status] ON [User]([Status]) WHERE [IsDeleted] = 0;
CREATE INDEX [IX_User_BranchId] ON [User]([BranchId]) WHERE [IsDeleted] = 0;
```

### Role Table
```sql
CREATE TABLE [dbo].[Role] (
    [RoleId] INT PRIMARY KEY IDENTITY(1,1),
    [RoleName] NVARCHAR(255) NOT NULL UNIQUE,
    [RoleCode] NVARCHAR(50) NOT NULL UNIQUE,
    [Description] NVARCHAR(MAX),
    [RoleType] VARCHAR(50), -- 'System', 'Organization', 'Custom'
    [BranchId] INT, -- NULL for system-wide roles
    [Status] VARCHAR(20) DEFAULT 'Active',
    [CreatedAt] DATETIME DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME,
    [CreatedBy] INT,
    [UpdatedBy] INT,
    [IsDeleted] BIT DEFAULT 0,
    FOREIGN KEY ([BranchId]) REFERENCES [Branch]([BranchId]),
    FOREIGN KEY ([CreatedBy]) REFERENCES [User]([UserId]),
    FOREIGN KEY ([UpdatedBy]) REFERENCES [User]([UserId])
);
```

### UserRole Mapping Table
```sql
CREATE TABLE [dbo].[UserRole] (
    [UserRoleId] INT PRIMARY KEY IDENTITY(1,1),
    [UserId] INT NOT NULL,
    [RoleId] INT NOT NULL,
    [AssignedAt] DATETIME DEFAULT GETUTCDATE(),
    [AssignedBy] INT,
    [ExpiresAt] DATETIME,
    [IsActive] BIT DEFAULT 1,
    FOREIGN KEY ([UserId]) REFERENCES [User]([UserId]),
    FOREIGN KEY ([RoleId]) REFERENCES [Role]([RoleId]),
    FOREIGN KEY ([AssignedBy]) REFERENCES [User]([UserId]),
    UNIQUE ([UserId], [RoleId])
);
```

### Permission Table
```sql
CREATE TABLE [dbo].[Permission] (
    [PermissionId] INT PRIMARY KEY IDENTITY(1,1),
    [PermissionName] NVARCHAR(255) NOT NULL UNIQUE,
    [PermissionCode] NVARCHAR(100) NOT NULL UNIQUE,
    [Module] NVARCHAR(100), -- HRM, Inventory, Sales, etc.
    [Description] NVARCHAR(MAX),
    [CreatedAt] DATETIME DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME,
    [IsDeleted] BIT DEFAULT 0
);
```

### RolePermission Mapping Table
```sql
CREATE TABLE [dbo].[RolePermission] (
    [RolePermissionId] INT PRIMARY KEY IDENTITY(1,1),
    [RoleId] INT NOT NULL,
    [PermissionId] INT NOT NULL,
    [AssignedAt] DATETIME DEFAULT GETUTCDATE(),
    [AssignedBy] INT,
    FOREIGN KEY ([RoleId]) REFERENCES [Role]([RoleId]),
    FOREIGN KEY ([PermissionId]) REFERENCES [Permission]([PermissionId]),
    FOREIGN KEY ([AssignedBy]) REFERENCES [User]([UserId]),
    UNIQUE ([RoleId], [PermissionId])
);
```

---

## 3. HRM MODULE SCHEMA

### Employee Table
```sql
CREATE TABLE [dbo].[Employee] (
    [EmployeeId] INT PRIMARY KEY IDENTITY(1,1),
    [EmployeeCode] NVARCHAR(50) NOT NULL UNIQUE,
    [FirstName] NVARCHAR(255) NOT NULL,
    [LastName] NVARCHAR(255),
    [Email] NVARCHAR(255),
    [PhoneNumber] NVARCHAR(20),
    [DateOfBirth] DATE,
    [Gender] VARCHAR(20), -- 'Male', 'Female', 'Other'
    [BranchId] INT NOT NULL,
    [DepartmentId] INT,
    [DesignationId] INT,
    [EmploymentType] VARCHAR(50), -- 'Permanent', 'Contract', 'Temporary'
    [JoiningDate] DATE NOT NULL,
    [SalaryStructureId] INT,
    [ReportingManagerId] INT,
    [Status] VARCHAR(20) DEFAULT 'Active', -- Active, On Leave, Resigned
    [CreatedAt] DATETIME DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME,
    [CreatedBy] INT,
    [UpdatedBy] INT,
    [IsDeleted] BIT DEFAULT 0,
    FOREIGN KEY ([BranchId]) REFERENCES [Branch]([BranchId]),
    FOREIGN KEY ([DepartmentId]) REFERENCES [Department]([DepartmentId]),
    FOREIGN KEY ([DesignationId]) REFERENCES [Designation]([DesignationId]),
    FOREIGN KEY ([SalaryStructureId]) REFERENCES [SalaryStructure]([SalaryStructureId]),
    FOREIGN KEY ([ReportingManagerId]) REFERENCES [Employee]([EmployeeId]),
    FOREIGN KEY ([CreatedBy]) REFERENCES [User]([UserId]),
    FOREIGN KEY ([UpdatedBy]) REFERENCES [User]([UserId])
);
CREATE INDEX [IX_Employee_BranchId] ON [Employee]([BranchId]) WHERE [IsDeleted] = 0;
CREATE INDEX [IX_Employee_DepartmentId] ON [Employee]([DepartmentId]) WHERE [IsDeleted] = 0;
```

### Employee Family Information
```sql
CREATE TABLE [dbo].[EmployeeFamily] (
    [FamilyMemberId] INT PRIMARY KEY IDENTITY(1,1),
    [EmployeeId] INT NOT NULL,
    [MemberName] NVARCHAR(255) NOT NULL,
    [Relationship] VARCHAR(50), -- 'Spouse', 'Child', 'Parent', 'Sibling'
    [DateOfBirth] DATE,
    [IsDependent] BIT DEFAULT 0,
    [CreatedAt] DATETIME DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME,
    [IsDeleted] BIT DEFAULT 0,
    FOREIGN KEY ([EmployeeId]) REFERENCES [Employee]([EmployeeId])
);
```

### Employee Education
```sql
CREATE TABLE [dbo].[EmployeeEducation] (
    [EducationId] INT PRIMARY KEY IDENTITY(1,1),
    [EmployeeId] INT NOT NULL,
    [InstitutionName] NVARCHAR(255) NOT NULL,
    [Degree] NVARCHAR(255),
    [Field] NVARCHAR(255),
    [GraduationYear] INT,
    [GradePercentage] DECIMAL(5,2),
    [CreatedAt] DATETIME DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME,
    [IsDeleted] BIT DEFAULT 0,
    FOREIGN KEY ([EmployeeId]) REFERENCES [Employee]([EmployeeId])
);
```

### Leave Management
```sql
CREATE TABLE [dbo].[LeaveType] (
    [LeaveTypeId] INT PRIMARY KEY IDENTITY(1,1),
    [LeaveTypeName] NVARCHAR(255) NOT NULL UNIQUE,
    [LeaveTypeCode] NVARCHAR(50) NOT NULL UNIQUE,
    [DefaultDaysPerYear] INT,
    [IsEncashable] BIT DEFAULT 0,
    [RequiresApproval] BIT DEFAULT 1,
    [Status] VARCHAR(20) DEFAULT 'Active',
    [CreatedAt] DATETIME DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME,
    [IsDeleted] BIT DEFAULT 0
);

CREATE TABLE [dbo].[LeaveRequest] (
    [LeaveRequestId] INT PRIMARY KEY IDENTITY(1,1),
    [EmployeeId] INT NOT NULL,
    [LeaveTypeId] INT NOT NULL,
    [StartDate] DATE NOT NULL,
    [EndDate] DATE NOT NULL,
    [TotalDays] DECIMAL(5,2) NOT NULL,
    [Reason] NVARCHAR(MAX),
    [Status] VARCHAR(20) DEFAULT 'Pending', -- Pending, Approved, Rejected
    [ApprovedBy] INT,
    [ApprovalDate] DATETIME,
    [ApprovalRemarks] NVARCHAR(MAX),
    [CreatedAt] DATETIME DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME,
    [CreatedBy] INT,
    [IsDeleted] BIT DEFAULT 0,
    FOREIGN KEY ([EmployeeId]) REFERENCES [Employee]([EmployeeId]),
    FOREIGN KEY ([LeaveTypeId]) REFERENCES [LeaveType]([LeaveTypeId]),
    FOREIGN KEY ([ApprovedBy]) REFERENCES [User]([UserId]),
    FOREIGN KEY ([CreatedBy]) REFERENCES [User]([UserId])
);
CREATE INDEX [IX_LeaveRequest_EmployeeId] ON [LeaveRequest]([EmployeeId]) WHERE [IsDeleted] = 0;
CREATE INDEX [IX_LeaveRequest_Status] ON [LeaveRequest]([Status]) WHERE [IsDeleted] = 0;
```

### Attendance Tracking
```sql
CREATE TABLE [dbo].[Attendance] (
    [AttendanceId] INT PRIMARY KEY IDENTITY(1,1),
    [EmployeeId] INT NOT NULL,
    [AttendanceDate] DATE NOT NULL,
    [CheckInTime] DATETIME,
    [CheckOutTime] DATETIME,
    [Status] VARCHAR(20), -- 'Present', 'Absent', 'Half Day', 'On Leave', 'Holiday'
    [WorkingHours] DECIMAL(5,2),
    [Remarks] NVARCHAR(MAX),
    [CreatedAt] DATETIME DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME,
    [CreatedBy] INT,
    [IsDeleted] BIT DEFAULT 0,
    FOREIGN KEY ([EmployeeId]) REFERENCES [Employee]([EmployeeId]),
    FOREIGN KEY ([CreatedBy]) REFERENCES [User]([UserId]),
    UNIQUE ([EmployeeId], [AttendanceDate])
);
CREATE INDEX [IX_Attendance_EmployeeId_Date] ON [Attendance]([EmployeeId], [AttendanceDate]) WHERE [IsDeleted] = 0;
```

### Salary Management
```sql
CREATE TABLE [dbo].[SalaryStructure] (
    [SalaryStructureId] INT PRIMARY KEY IDENTITY(1,1),
    [StructureName] NVARCHAR(255) NOT NULL UNIQUE,
    [StructureCode] NVARCHAR(50) NOT NULL UNIQUE,
    [Description] NVARCHAR(MAX),
    [EffectiveDate] DATE NOT NULL,
    [Status] VARCHAR(20) DEFAULT 'Active',
    [CreatedAt] DATETIME DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME,
    [CreatedBy] INT,
    [IsDeleted] BIT DEFAULT 0,
    FOREIGN KEY ([CreatedBy]) REFERENCES [User]([UserId])
);

CREATE TABLE [dbo].[SalaryComponent] (
    [SalaryComponentId] INT PRIMARY KEY IDENTITY(1,1),
    [SalaryStructureId] INT NOT NULL,
    [ComponentName] NVARCHAR(255) NOT NULL,
    [ComponentType] VARCHAR(50), -- 'Earning', 'Deduction', 'Allowance'
    [ComponentValue] DECIMAL(10,2),
    [ValueType] VARCHAR(50), -- 'Fixed', 'Percentage'
    [CalculationRule] NVARCHAR(MAX),
    [Order] INT,
    [IsActive] BIT DEFAULT 1,
    [CreatedAt] DATETIME DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME,
    [IsDeleted] BIT DEFAULT 0,
    FOREIGN KEY ([SalaryStructureId]) REFERENCES [SalaryStructure]([SalaryStructureId])
);

CREATE TABLE [dbo].[SalarySlip] (
    [SalarySlipId] INT PRIMARY KEY IDENTITY(1,1),
    [EmployeeId] INT NOT NULL,
    [SalaryMonth] DATE NOT NULL,
    [BasicSalary] DECIMAL(12,2),
    [TotalEarnings] DECIMAL(12,2),
    [TotalDeductions] DECIMAL(12,2),
    [NetSalary] DECIMAL(12,2),
    [Status] VARCHAR(20) DEFAULT 'Draft', -- Draft, Approved, Paid
    [PaymentDate] DATE,
    [CreatedAt] DATETIME DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME,
    [CreatedBy] INT,
    [IsDeleted] BIT DEFAULT 0,
    FOREIGN KEY ([EmployeeId]) REFERENCES [Employee]([EmployeeId]),
    FOREIGN KEY ([CreatedBy]) REFERENCES [User]([UserId]),
    UNIQUE ([EmployeeId], [SalaryMonth])
);
```

### Loan Management
```sql
CREATE TABLE [dbo].[EmployeeLoan] (
    [LoanId] INT PRIMARY KEY IDENTITY(1,1),
    [EmployeeId] INT NOT NULL,
    [LoanType] VARCHAR(50), -- 'Personal', 'Emergency', 'Festival', 'House'
    [LoanAmount] DECIMAL(12,2) NOT NULL,
    [SanctionedAmount] DECIMAL(12,2),
    [SanctionDate] DATE,
    [InterestRate] DECIMAL(5,2),
    [TenureMonths] INT,
    [EMI] DECIMAL(10,2),
    [Status] VARCHAR(20) DEFAULT 'Pending', -- Pending, Approved, Disbursed, Closed, Defaulted
    [DisbursementDate] DATE,
    [ApprovedBy] INT,
    [Remarks] NVARCHAR(MAX),
    [CreatedAt] DATETIME DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME,
    [CreatedBy] INT,
    [IsDeleted] BIT DEFAULT 0,
    FOREIGN KEY ([EmployeeId]) REFERENCES [Employee]([EmployeeId]),
    FOREIGN KEY ([ApprovedBy]) REFERENCES [User]([UserId]),
    FOREIGN KEY ([CreatedBy]) REFERENCES [User]([UserId])
);

CREATE TABLE [dbo].[LoanRepayment] (
    [RepaymentId] INT PRIMARY KEY IDENTITY(1,1),
    [LoanId] INT NOT NULL,
    [EMINumber] INT,
    [DueDate] DATE NOT NULL,
    [PaidAmount] DECIMAL(10,2),
    [PaidDate] DATE,
    [Status] VARCHAR(20), -- 'Pending', 'Paid', 'Overdue'
    [CreatedAt] DATETIME DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME,
    [IsDeleted] BIT DEFAULT 0,
    FOREIGN KEY ([LoanId]) REFERENCES [EmployeeLoan]([LoanId]),
    UNIQUE ([LoanId], [EMINumber])
);
```

### Provident Fund & Gratuity
```sql
CREATE TABLE [dbo].[ProvidentFund] (
    [PFId] INT PRIMARY KEY IDENTITY(1,1),
    [EmployeeId] INT NOT NULL,
    [EmployeeContribution] DECIMAL(12,2),
    [EmployerContribution] DECIMAL(12,2),
    [TotalBalance] DECIMAL(12,2),
    [JoiningDate] DATE,
    [ContributionMonth] DATE,
    [Status] VARCHAR(20), -- 'Active', 'Withdrawn', 'Closed'
    [CreatedAt] DATETIME DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME,
    [IsDeleted] BIT DEFAULT 0,
    FOREIGN KEY ([EmployeeId]) REFERENCES [Employee]([EmployeeId]),
    UNIQUE ([EmployeeId], [ContributionMonth])
);

CREATE TABLE [dbo].[GratuityFund] (
    [GratuityId] INT PRIMARY KEY IDENTITY(1,1),
    [EmployeeId] INT NOT NULL,
    [YearsOfService] DECIMAL(5,2),
    [GratuityAmount] DECIMAL(12,2),
    [SalaryPerDay] DECIMAL(10,2),
    [Status] VARCHAR(20), -- 'Accrued', 'Paid', 'Forfeited'
    [PaidDate] DATE,
    [CreatedAt] DATETIME DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME,
    [IsDeleted] BIT DEFAULT 0,
    FOREIGN KEY ([EmployeeId]) REFERENCES [Employee]([EmployeeId])
);
```

### KPI Management
```sql
CREATE TABLE [dbo].[KPITemplate] (
    [KPITemplateId] INT PRIMARY KEY IDENTITY(1,1),
    [KPIName] NVARCHAR(255) NOT NULL,
    [KPICode] NVARCHAR(50) NOT NULL UNIQUE,
    [Description] NVARCHAR(MAX),
    [DesignationId] INT,
    [DepartmentId] INT,
    [Frequency] VARCHAR(50), -- 'Monthly', 'Quarterly', 'Annually'
    [Status] VARCHAR(20) DEFAULT 'Active',
    [CreatedAt] DATETIME DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME,
    [IsDeleted] BIT DEFAULT 0,
    FOREIGN KEY ([DesignationId]) REFERENCES [Designation]([DesignationId]),
    FOREIGN KEY ([DepartmentId]) REFERENCES [Department]([DepartmentId])
);

CREATE TABLE [dbo].[EmployeeKPI] (
    [EmployeeKPIId] INT PRIMARY KEY IDENTITY(1,1),
    [EmployeeId] INT NOT NULL,
    [KPITemplateId] INT NOT NULL,
    [PeriodStart] DATE NOT NULL,
    [PeriodEnd] DATE NOT NULL,
    [TargetValue] DECIMAL(10,2),
    [AchievedValue] DECIMAL(10,2),
    [Percentage] DECIMAL(5,2),
    [Status] VARCHAR(20), -- 'InProgress', 'Completed', 'Reviewed'
    [ReviewedBy] INT,
    [ReviewDate] DATETIME,
    [Remarks] NVARCHAR(MAX),
    [CreatedAt] DATETIME DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME,
    [CreatedBy] INT,
    [IsDeleted] BIT DEFAULT 0,
    FOREIGN KEY ([EmployeeId]) REFERENCES [Employee]([EmployeeId]),
    FOREIGN KEY ([KPITemplateId]) REFERENCES [KPITemplate]([KPITemplateId]),
    FOREIGN KEY ([ReviewedBy]) REFERENCES [User]([UserId]),
    FOREIGN KEY ([CreatedBy]) REFERENCES [User]([UserId])
);
```

---

## 4. INVENTORY MODULE SCHEMA

### Brand & Category Hierarchy
```sql
CREATE TABLE [dbo].[Brand] (
    [BrandId] INT PRIMARY KEY IDENTITY(1,1),
    [BrandName] NVARCHAR(255) NOT NULL UNIQUE,
    [BrandCode] NVARCHAR(50) NOT NULL UNIQUE,
    [Description] NVARCHAR(MAX),
    [Status] VARCHAR(20) DEFAULT 'Active',
    [CreatedAt] DATETIME DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME,
    [CreatedBy] INT,
    [IsDeleted] BIT DEFAULT 0,
    FOREIGN KEY ([CreatedBy]) REFERENCES [User]([UserId])
);

CREATE TABLE [dbo].[Category] (
    [CategoryId] INT PRIMARY KEY IDENTITY(1,1),
    [CategoryName] NVARCHAR(255) NOT NULL UNIQUE,
    [CategoryCode] NVARCHAR(50) NOT NULL UNIQUE,
    [Description] NVARCHAR(MAX),
    [Status] VARCHAR(20) DEFAULT 'Active',
    [CreatedAt] DATETIME DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME,
    [CreatedBy] INT,
    [IsDeleted] BIT DEFAULT 0,
    FOREIGN KEY ([CreatedBy]) REFERENCES [User]([UserId])
);

CREATE TABLE [dbo].[SubCategory] (
    [SubCategoryId] INT PRIMARY KEY IDENTITY(1,1),
    [SubCategoryName] NVARCHAR(255) NOT NULL,
    [SubCategoryCode] NVARCHAR(50) NOT NULL,
    [CategoryId] INT NOT NULL,
    [Description] NVARCHAR(MAX),
    [Status] VARCHAR(20) DEFAULT 'Active',
    [CreatedAt] DATETIME DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME,
    [CreatedBy] INT,
    [IsDeleted] BIT DEFAULT 0,
    FOREIGN KEY ([CategoryId]) REFERENCES [Category]([CategoryId]),
    FOREIGN KEY ([CreatedBy]) REFERENCES [User]([UserId]),
    UNIQUE ([SubCategoryCode], [CategoryId])
);
```

### Product Master
```sql
CREATE TABLE [dbo].[Product] (
    [ProductId] INT PRIMARY KEY IDENTITY(1,1),
    [ProductCode] NVARCHAR(100) NOT NULL UNIQUE,
    [ProductName] NVARCHAR(255) NOT NULL,
    [BrandId] INT,
    [CategoryId] INT NOT NULL,
    [SubCategoryId] INT,
    [Description] NVARCHAR(MAX),
    [HSNCode] NVARCHAR(50),
    [UnitOfMeasure] VARCHAR(50), -- 'Piece', 'kg', 'Liter', etc.
    [CostPrice] DECIMAL(10,2),
    [SellingPrice] DECIMAL(10,2),
    [ReorderLevel] INT,
    [ReorderQuantity] INT,
    [BarCode] NVARCHAR(100),
    [SKU] NVARCHAR(100),
    [Status] VARCHAR(20) DEFAULT 'Active',
    [CreatedAt] DATETIME DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME,
    [CreatedBy] INT,
    [UpdatedBy] INT,
    [IsDeleted] BIT DEFAULT 0,
    FOREIGN KEY ([BrandId]) REFERENCES [Brand]([BrandId]),
    FOREIGN KEY ([CategoryId]) REFERENCES [Category]([CategoryId]),
    FOREIGN KEY ([SubCategoryId]) REFERENCES [SubCategory]([SubCategoryId]),
    FOREIGN KEY ([CreatedBy]) REFERENCES [User]([UserId]),
    FOREIGN KEY ([UpdatedBy]) REFERENCES [User]([UserId])
);
CREATE INDEX [IX_Product_BarCode] ON [Product]([BarCode]) WHERE [IsDeleted] = 0;
CREATE INDEX [IX_Product_SKU] ON [Product]([SKU]) WHERE [IsDeleted] = 0;
CREATE INDEX [IX_Product_Status] ON [Product]([Status]) WHERE [IsDeleted] = 0;

CREATE TABLE [dbo].[ProductSpecification] (
    [SpecificationId] INT PRIMARY KEY IDENTITY(1,1),
    [ProductId] INT NOT NULL,
    [SpecificationKey] NVARCHAR(255),
    [SpecificationValue] NVARCHAR(255),
    [CreatedAt] DATETIME DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME,
    [IsDeleted] BIT DEFAULT 0,
    FOREIGN KEY ([ProductId]) REFERENCES [Product]([ProductId])
);
```

### Stock Management
```sql
CREATE TABLE [dbo].[Stock] (
    [StockId] INT PRIMARY KEY IDENTITY(1,1),
    [ProductId] INT NOT NULL,
    [BranchId] INT NOT NULL,
    [CurrentQuantity] INT DEFAULT 0,
    [ReservedQuantity] INT DEFAULT 0,
    [AvailableQuantity] INT DEFAULT 0,
    [LastRestockDate] DATE,
    [LastSaleDate] DATE,
    [LeadTimeDays] INT,
    [CreatedAt] DATETIME DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME,
    [IsDeleted] BIT DEFAULT 0,
    FOREIGN KEY ([ProductId]) REFERENCES [Product]([ProductId]),
    FOREIGN KEY ([BranchId]) REFERENCES [Branch]([BranchId]),
    UNIQUE ([ProductId], [BranchId])
);
CREATE INDEX [IX_Stock_CurrentQuantity] ON [Stock]([CurrentQuantity]) WHERE [IsDeleted] = 0;

CREATE TABLE [dbo].[DepotStock] (
    [DepotStockId] INT PRIMARY KEY IDENTITY(1,1),
    [ProductId] INT NOT NULL,
    [DepotId] INT NOT NULL,
    [DepotQuantity] INT DEFAULT 0,
    [ReservedQuantity] INT DEFAULT 0,
    [AvailableQuantity] INT DEFAULT 0,
    [UpdatedAt] DATETIME DEFAULT GETUTCDATE(),
    [IsDeleted] BIT DEFAULT 0,
    FOREIGN KEY ([ProductId]) REFERENCES [Product]([ProductId]),
    FOREIGN KEY ([DepotId]) REFERENCES [Depot]([DepotId]),
    UNIQUE ([ProductId], [DepotId])
);

CREATE TABLE [dbo].[NationalStock] (
    [NationalStockId] INT PRIMARY KEY IDENTITY(1,1),
    [ProductId] INT NOT NULL,
    [TotalQuantity] INT DEFAULT 0,
    [ReservedQuantity] INT DEFAULT 0,
    [AvailableQuantity] INT DEFAULT 0,
    [UpdatedAt] DATETIME DEFAULT GETUTCDATE(),
    [IsDeleted] BIT DEFAULT 0,
    FOREIGN KEY ([ProductId]) REFERENCES [Product]([ProductId]),
    UNIQUE ([ProductId])
);
```

### Stock Transactions
```sql
CREATE TABLE [dbo].[StockTransaction] (
    [TransactionId] INT PRIMARY KEY IDENTITY(1,1),
    [ProductId] INT NOT NULL,
    [BranchId] INT NOT NULL,
    [TransactionType] VARCHAR(50), -- 'StockIn', 'StockOut', 'Transfer', 'Adjustment'
    [ReferenceType] VARCHAR(50), -- 'PurchaseOrder', 'SalesInvoice', 'Transfer', 'Manual'
    [ReferenceId] INT,
    [Quantity] INT NOT NULL,
    [PreviousQuantity] INT,
    [UpdatedQuantity] INT,
    [Notes] NVARCHAR(MAX),
    [CreatedAt] DATETIME DEFAULT GETUTCDATE(),
    [CreatedBy] INT,
    [IsDeleted] BIT DEFAULT 0,
    FOREIGN KEY ([ProductId]) REFERENCES [Product]([ProductId]),
    FOREIGN KEY ([BranchId]) REFERENCES [Branch]([BranchId]),
    FOREIGN KEY ([CreatedBy]) REFERENCES [User]([UserId])
);
CREATE INDEX [IX_StockTransaction_Date] ON [StockTransaction]([CreatedAt]) WHERE [IsDeleted] = 0;
CREATE INDEX [IX_StockTransaction_Type] ON [StockTransaction]([TransactionType]) WHERE [IsDeleted] = 0;
```

---

## 5. SALES MODULE SCHEMA

### Sales Order & Invoice
```sql
CREATE TABLE [dbo].[SalesOrder] (
    [SalesOrderId] INT PRIMARY KEY IDENTITY(1,1),
    [SalesOrderNo] NVARCHAR(50) NOT NULL UNIQUE,
    [OrderDate] DATE NOT NULL,
    [CustomerId] INT NOT NULL,
    [BranchId] INT NOT NULL,
    [SalesUserId] INT NOT NULL,
    [OrderStatus] VARCHAR(50) DEFAULT 'Pending', -- Pending, Confirmed, Invoiced, Delivered
    [DeliveryDate] DATE,
    [ShippingAddress] NVARCHAR(MAX),
    [Notes] NVARCHAR(MAX),
    [CreatedAt] DATETIME DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME,
    [CreatedBy] INT,
    [UpdatedBy] INT,
    [IsDeleted] BIT DEFAULT 0,
    FOREIGN KEY ([CustomerId]) REFERENCES [Customer]([CustomerId]),
    FOREIGN KEY ([BranchId]) REFERENCES [Branch]([BranchId]),
    FOREIGN KEY ([SalesUserId]) REFERENCES [Employee]([EmployeeId]),
    FOREIGN KEY ([CreatedBy]) REFERENCES [User]([UserId]),
    FOREIGN KEY ([UpdatedBy]) REFERENCES [User]([UserId])
);
CREATE INDEX [IX_SalesOrder_Date] ON [SalesOrder]([OrderDate]) WHERE [IsDeleted] = 0;
CREATE INDEX [IX_SalesOrder_Customer] ON [SalesOrder]([CustomerId]) WHERE [IsDeleted] = 0;

CREATE TABLE [dbo].[SalesOrderItem] (
    [SalesOrderItemId] INT PRIMARY KEY IDENTITY(1,1),
    [SalesOrderId] INT NOT NULL,
    [ProductId] INT NOT NULL,
    [Quantity] INT NOT NULL,
    [UnitPrice] DECIMAL(10,2) NOT NULL,
    [Discount] DECIMAL(10,2) DEFAULT 0,
    [TaxAmount] DECIMAL(10,2) DEFAULT 0,
    [LineTotal] DECIMAL(12,2) NOT NULL,
    [CreatedAt] DATETIME DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME,
    [IsDeleted] BIT DEFAULT 0,
    FOREIGN KEY ([SalesOrderId]) REFERENCES [SalesOrder]([SalesOrderId]),
    FOREIGN KEY ([ProductId]) REFERENCES [Product]([ProductId])
);

CREATE TABLE [dbo].[SalesInvoice] (
    [InvoiceId] INT PRIMARY KEY IDENTITY(1,1),
    [InvoiceNo] NVARCHAR(50) NOT NULL UNIQUE,
    [SalesOrderId] INT,
    [CustomerId] INT NOT NULL,
    [BranchId] INT NOT NULL,
    [SalesUserId] INT,
    [InvoiceDate] DATE NOT NULL,
    [DueDate] DATE,
    [Subtotal] DECIMAL(12,2) NOT NULL,
    [DiscountAmount] DECIMAL(10,2) DEFAULT 0,
    [TaxAmount] DECIMAL(10,2) DEFAULT 0,
    [TotalAmount] DECIMAL(12,2) NOT NULL,
    [PaymentStatus] VARCHAR(50) DEFAULT 'Pending', -- Pending, PartiallyPaid, Paid
    [InvoiceStatus] VARCHAR(50) DEFAULT 'Draft', -- Draft, Issued, Cancelled
    [Notes] NVARCHAR(MAX),
    [CreatedAt] DATETIME DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME,
    [CreatedBy] INT,
    [UpdatedBy] INT,
    [IsDeleted] BIT DEFAULT 0,
    FOREIGN KEY ([SalesOrderId]) REFERENCES [SalesOrder]([SalesOrderId]),
    FOREIGN KEY ([CustomerId]) REFERENCES [Customer]([CustomerId]),
    FOREIGN KEY ([BranchId]) REFERENCES [Branch]([BranchId]),
    FOREIGN KEY ([SalesUserId]) REFERENCES [Employee]([EmployeeId]),
    FOREIGN KEY ([CreatedBy]) REFERENCES [User]([UserId]),
    FOREIGN KEY ([UpdatedBy]) REFERENCES [User]([UserId])
);
CREATE INDEX [IX_SalesInvoice_Date] ON [SalesInvoice]([InvoiceDate]) WHERE [IsDeleted] = 0;
CREATE INDEX [IX_SalesInvoice_PaymentStatus] ON [SalesInvoice]([PaymentStatus]) WHERE [IsDeleted] = 0;

CREATE TABLE [dbo].[SalesInvoiceItem] (
    [InvoiceItemId] INT PRIMARY KEY IDENTITY(1,1),
    [InvoiceId] INT NOT NULL,
    [ProductId] INT NOT NULL,
    [Quantity] INT NOT NULL,
    [UnitPrice] DECIMAL(10,2) NOT NULL,
    [Discount] DECIMAL(10,2) DEFAULT 0,
    [TaxAmount] DECIMAL(10,2) DEFAULT 0,
    [LineTotal] DECIMAL(12,2) NOT NULL,
    [CreatedAt] DATETIME DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME,
    [IsDeleted] BIT DEFAULT 0,
    FOREIGN KEY ([InvoiceId]) REFERENCES [SalesInvoice]([InvoiceId]),
    FOREIGN KEY ([ProductId]) REFERENCES [Product]([ProductId])
);
```

### Payment & Collection
```sql
CREATE TABLE [dbo].[Payment] (
    [PaymentId] INT PRIMARY KEY IDENTITY(1,1),
    [PaymentNo] NVARCHAR(50) NOT NULL UNIQUE,
    [InvoiceId] INT NOT NULL,
    [CustomerId] INT NOT NULL,
    [PaymentMethod] VARCHAR(50), -- 'Cash', 'Check', 'Online', 'Card'
    [PaymentAmount] DECIMAL(12,2) NOT NULL,
    [PaymentDate] DATE NOT NULL,
    [ReceiptNo] NVARCHAR(50),
    [BankName] NVARCHAR(255),
    [CheckNo] NVARCHAR(50),
    [ReferenceNo] NVARCHAR(100),
    [Status] VARCHAR(20) DEFAULT 'Completed', -- Completed, Pending, Cancelled
    [Notes] NVARCHAR(MAX),
    [CreatedAt] DATETIME DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME,
    [CreatedBy] INT,
    [IsDeleted] BIT DEFAULT 0,
    FOREIGN KEY ([InvoiceId]) REFERENCES [SalesInvoice]([InvoiceId]),
    FOREIGN KEY ([CustomerId]) REFERENCES [Customer]([CustomerId]),
    FOREIGN KEY ([CreatedBy]) REFERENCES [User]([UserId])
);
CREATE INDEX [IX_Payment_Date] ON [Payment]([PaymentDate]) WHERE [IsDeleted] = 0;

CREATE TABLE [dbo].[Collection] (
    [CollectionId] INT PRIMARY KEY IDENTITY(1,1),
    [CollectionNo] NVARCHAR(50) NOT NULL UNIQUE,
    [CustomerId] INT NOT NULL,
    [BranchId] INT NOT NULL,
    [CollectionAmount] DECIMAL(12,2) NOT NULL,
    [CollectionDate] DATE NOT NULL,
    [CollectionType] VARCHAR(50), -- 'PartialCollection', 'FullCollection', 'AdvanceCollection'
    [FollowUpRequired] BIT DEFAULT 0,
    [NextFollowUpDate] DATE,
    [FollowUpNotes] NVARCHAR(MAX),
    [Status] VARCHAR(20) DEFAULT 'Active',
    [CreatedAt] DATETIME DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME,
    [CreatedBy] INT,
    [IsDeleted] BIT DEFAULT 0,
    FOREIGN KEY ([CustomerId]) REFERENCES [Customer]([CustomerId]),
    FOREIGN KEY ([BranchId]) REFERENCES [Branch]([BranchId]),
    FOREIGN KEY ([CreatedBy]) REFERENCES [User]([UserId])
);
```

---

## 6. CUSTOMER MODULE SCHEMA

### Customer Master
```sql
CREATE TABLE [dbo].[Customer] (
    [CustomerId] INT PRIMARY KEY IDENTITY(1,1),
    [CustomerCode] NVARCHAR(50) NOT NULL UNIQUE,
    [CustomerName] NVARCHAR(255) NOT NULL,
    [Email] NVARCHAR(255),
    [PhoneNumber] NVARCHAR(20),
    [AlternatePhone] NVARCHAR(20),
    [BillingAddress] NVARCHAR(MAX),
    [ShippingAddress] NVARCHAR(MAX),
    [City] NVARCHAR(100),
    [State] NVARCHAR(100),
    [Country] NVARCHAR(100),
    [PinCode] NVARCHAR(20),
    [TaxId] NVARCHAR(50),
    [CreditLimit] DECIMAL(12,2),
    [AvailableCredit] DECIMAL(12,2),
    [CustomerType] VARCHAR(50), -- 'Retail', 'Wholesale', 'Distributor', 'Corporate'
    [PrimaryContact] NVARCHAR(255),
    [Status] VARCHAR(20) DEFAULT 'Active',
    [CreatedAt] DATETIME DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME,
    [CreatedBy] INT,
    [UpdatedBy] INT,
    [IsDeleted] BIT DEFAULT 0,
    FOREIGN KEY ([CreatedBy]) REFERENCES [User]([UserId]),
    FOREIGN KEY ([UpdatedBy]) REFERENCES [User]([UserId])
);
CREATE INDEX [IX_Customer_Status] ON [Customer]([Status]) WHERE [IsDeleted] = 0;
CREATE INDEX [IX_Customer_Type] ON [Customer]([CustomerType]) WHERE [IsDeleted] = 0;

CREATE TABLE [dbo].[CustomerContact] (
    [ContactId] INT PRIMARY KEY IDENTITY(1,1),
    [CustomerId] INT NOT NULL,
    [ContactName] NVARCHAR(255),
    [Designation] NVARCHAR(255),
    [Email] NVARCHAR(255),
    [PhoneNumber] NVARCHAR(20),
    [IsPrimary] BIT DEFAULT 0,
    [CreatedAt] DATETIME DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME,
    [IsDeleted] BIT DEFAULT 0,
    FOREIGN KEY ([CustomerId]) REFERENCES [Customer]([CustomerId])
);
```

---

## 7. ACCOUNTING MODULE SCHEMA

### Ledger Setup
```sql
CREATE TABLE [dbo].[LedgerGroup] (
    [LedgerGroupId] INT PRIMARY KEY IDENTITY(1,1),
    [GroupName] NVARCHAR(255) NOT NULL UNIQUE,
    [GroupCode] NVARCHAR(50) NOT NULL UNIQUE,
    [GroupType] VARCHAR(50), -- 'Asset', 'Liability', 'Equity', 'Revenue', 'Expense'
    [Nature] VARCHAR(50), -- 'Debit', 'Credit'
    [CreatedAt] DATETIME DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME,
    [IsDeleted] BIT DEFAULT 0
);

CREATE TABLE [dbo].[Ledger] (
    [LedgerId] INT PRIMARY KEY IDENTITY(1,1),
    [LedgerCode] NVARCHAR(100) NOT NULL UNIQUE,
    [LedgerName] NVARCHAR(255) NOT NULL,
    [LedgerGroupId] INT NOT NULL,
    [LedgerType] VARCHAR(50), -- 'General', 'Subsidiary'
    [OpeningBalance] DECIMAL(12,2),
    [OpeningDate] DATE,
    [Status] VARCHAR(20) DEFAULT 'Active',
    [CreatedAt] DATETIME DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME,
    [CreatedBy] INT,
    [IsDeleted] BIT DEFAULT 0,
    FOREIGN KEY ([LedgerGroupId]) REFERENCES [LedgerGroup]([LedgerGroupId]),
    FOREIGN KEY ([CreatedBy]) REFERENCES [User]([UserId])
);

CREATE TABLE [dbo].[SubLedger] (
    [SubLedgerId] INT PRIMARY KEY IDENTITY(1,1),
    [SubLedgerCode] NVARCHAR(100) NOT NULL UNIQUE,
    [SubLedgerName] NVARCHAR(255) NOT NULL,
    [LedgerId] INT NOT NULL,
    [EntityType] VARCHAR(50), -- 'Customer', 'Supplier', 'Employee'
    [EntityId] INT,
    [OpeningBalance] DECIMAL(12,2),
    [Status] VARCHAR(20) DEFAULT 'Active',
    [CreatedAt] DATETIME DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME,
    [IsDeleted] BIT DEFAULT 0,
    FOREIGN KEY ([LedgerId]) REFERENCES [Ledger]([LedgerId])
);
```

### Vouchers
```sql
CREATE TABLE [dbo].[VoucherType] (
    [VoucherTypeId] INT PRIMARY KEY IDENTITY(1,1),
    [VoucherTypeName] NVARCHAR(255) NOT NULL UNIQUE,
    [VoucherTypeCode] NVARCHAR(50) NOT NULL UNIQUE,
    [VoucherPrefix] NVARCHAR(10),
    [Description] NVARCHAR(MAX),
    [Status] VARCHAR(20) DEFAULT 'Active',
    [CreatedAt] DATETIME DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME,
    [IsDeleted] BIT DEFAULT 0
);

CREATE TABLE [dbo].[Voucher] (
    [VoucherId] INT PRIMARY KEY IDENTITY(1,1),
    [VoucherNo] NVARCHAR(50) NOT NULL UNIQUE,
    [VoucherTypeId] INT NOT NULL,
    [VoucherDate] DATE NOT NULL,
    [ReferenceNo] NVARCHAR(100),
    [BranchId] INT,
    [Description] NVARCHAR(MAX),
    [TotalDebit] DECIMAL(12,2) DEFAULT 0,
    [TotalCredit] DECIMAL(12,2) DEFAULT 0,
    [Status] VARCHAR(20) DEFAULT 'Draft', -- Draft, Posted, Cancelled
    [CreatedAt] DATETIME DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME,
    [CreatedBy] INT,
    [UpdatedBy] INT,
    [IsDeleted] BIT DEFAULT 0,
    FOREIGN KEY ([VoucherTypeId]) REFERENCES [VoucherType]([VoucherTypeId]),
    FOREIGN KEY ([BranchId]) REFERENCES [Branch]([BranchId]),
    FOREIGN KEY ([CreatedBy]) REFERENCES [User]([UserId]),
    FOREIGN KEY ([UpdatedBy]) REFERENCES [User]([UserId])
);
```

### Journal Entries
```sql
CREATE TABLE [dbo].[JournalEntry] (
    [JournalEntryId] INT PRIMARY KEY IDENTITY(1,1),
    [VoucherId] INT NOT NULL,
    [LedgerId] INT NOT NULL,
    [SubLedgerId] INT,
    [EntryType] VARCHAR(10), -- 'Debit', 'Credit'
    [Amount] DECIMAL(12,2) NOT NULL,
    [Description] NVARCHAR(MAX),
    [LineNo] INT,
    [CreatedAt] DATETIME DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME,
    [IsDeleted] BIT DEFAULT 0,
    FOREIGN KEY ([VoucherId]) REFERENCES [Voucher]([VoucherId]),
    FOREIGN KEY ([LedgerId]) REFERENCES [Ledger]([LedgerId]),
    FOREIGN KEY ([SubLedgerId]) REFERENCES [SubLedger]([SubLedgerId])
);
CREATE INDEX [IX_JournalEntry_Ledger] ON [JournalEntry]([LedgerId]) WHERE [IsDeleted] = 0;
```

---

## 8. SETTINGS & CONFIGURATION SCHEMA

### System Configuration
```sql
CREATE TABLE [dbo].[SystemSettings] (
    [SettingId] INT PRIMARY KEY IDENTITY(1,1),
    [SettingKey] NVARCHAR(255) NOT NULL UNIQUE,
    [SettingValue] NVARCHAR(MAX),
    [SettingType] VARCHAR(50), -- 'String', 'Number', 'Boolean', 'Date'
    [Description] NVARCHAR(MAX),
    [Category] NVARCHAR(100),
    [UpdatedAt] DATETIME DEFAULT GETUTCDATE(),
    [UpdatedBy] INT,
    FOREIGN KEY ([UpdatedBy]) REFERENCES [User]([UserId])
);

-- Key Settings Examples:
-- VAT_ENABLED = 'true/false'
-- VAT_RATE = '5'
-- FINANCIAL_YEAR_START = 'April 01'
-- CURRENCY = 'INR'
-- TIMEZONE = 'Asia/Kolkata'
-- DECIMAL_PLACES = '2'
```

### Audit Log
```sql
CREATE TABLE [dbo].[AuditLog] (
    [AuditLogId] BIGINT PRIMARY KEY IDENTITY(1,1),
    [UserId] INT,
    [TableName] NVARCHAR(255),
    [RecordId] INT,
    [Action] VARCHAR(50), -- 'INSERT', 'UPDATE', 'DELETE'
    [OldValues] NVARCHAR(MAX),
    [NewValues] NVARCHAR(MAX),
    [IpAddress] NVARCHAR(50),
    [CreatedAt] DATETIME DEFAULT GETUTCDATE(),
    FOREIGN KEY ([UserId]) REFERENCES [User]([UserId])
);
CREATE INDEX [IX_AuditLog_Date] ON [AuditLog]([CreatedAt]);
```

### Tax Configuration (VAT Implementation)
```sql
CREATE TABLE [dbo].[TaxCategory] (
    [TaxCategoryId] INT PRIMARY KEY IDENTITY(1,1),
    [TaxCategoryName] NVARCHAR(255) NOT NULL UNIQUE,
    [TaxCategoryCode] NVARCHAR(50) NOT NULL UNIQUE,
    [TaxRate] DECIMAL(5,2),
    [Description] NVARCHAR(MAX),
    [Status] VARCHAR(20) DEFAULT 'Active',
    [CreatedAt] DATETIME DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME,
    [IsDeleted] BIT DEFAULT 0
);

CREATE TABLE [dbo].[ProductTaxMapping] (
    [MappingId] INT PRIMARY KEY IDENTITY(1,1),
    [ProductId] INT NOT NULL,
    [TaxCategoryId] INT NOT NULL,
    [EffectiveDate] DATE,
    [ExpiryDate] DATE,
    [CreatedAt] DATETIME DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME,
    [IsDeleted] BIT DEFAULT 0,
    FOREIGN KEY ([ProductId]) REFERENCES [Product]([ProductId]),
    FOREIGN KEY ([TaxCategoryId]) REFERENCES [TaxCategory]([TaxCategoryId]),
    UNIQUE ([ProductId], [TaxCategoryId])
);
```

---

## Database Design Principles

1. **Soft Deletes**: All tables include `IsDeleted` flag for data retention
2. **Audit Trail**: `CreatedAt`, `UpdatedAt`, `CreatedBy`, `UpdatedBy` on all transactional tables
3. **Indexing Strategy**: Indexes on frequently queried columns and foreign keys
4. **Normalization**: 3NF design to minimize data redundancy
5. **Performance**: Denormalized stock tables for read efficiency
6. **Referential Integrity**: Cascade rules and constraints enforce data consistency
7. **Multi-tenancy Ready**: Organizational hierarchy enables branch-level data isolation

## Capacity Planning

| Table | Estimated Records | Storage | Growth Rate |
|-------|-------------------|---------|-------------|
| Employee | 5,000 | 50MB | Quarterly |
| Product | 50,000 | 100MB | Monthly |
| Stock Transaction | 10M | 2GB | Daily |
| Sales Invoice | 2M | 500MB | Monthly |
| Journal Entry | 5M | 800MB | Weekly |
| Audit Log | Unlimited | Purged Annually | Daily |

## Optimization Queries

```sql
-- Enable Query Store for monitoring
ALTER DATABASE [NovieTechDB] SET QUERY_STORE = ON;

-- Update Statistics
EXEC sp_updatestats;

-- Identify Missing Indexes
SELECT * FROM sys.dm_db_missing_index_details;

-- Fragmentation Check
SELECT * FROM sys.dm_db_index_physical_stats;
```

