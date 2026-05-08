# API Endpoints & Security Model

## API Architecture

### Base URL
```
https://api.novietech.com/api/v1
```

### Authentication
```
Authorization: Bearer {JWT_TOKEN}
Content-Type: application/json
X-Request-ID: {UUID} (optional, for tracing)
```

---

## Authentication Endpoints

### POST /auth/login
**Description**: User login with credentials
```
Request:
{
  "username": "user@novietech.com",
  "password": "secured_password"
}

Response (200):
{
  "token": "eyJhbGc...",
  "refreshToken": "eyJhbGc...",
  "expiresIn": 3600,
  "user": {
    "userId": 1,
    "username": "user@novietech.com",
    "firstName": "John",
    "lastName": "Doe",
    "roles": ["SalesUser"],
    "branchId": 5,
    "permissions": ["Sales.Create", "Sales.Read"]
  }
}

Error (401): Invalid credentials
```

### POST /auth/refresh-token
**Description**: Refresh expired JWT token
```
Request:
{
  "refreshToken": "eyJhbGc..."
}

Response (200):
{
  "token": "eyJhbGc...",
  "expiresIn": 3600
}
```

### POST /auth/logout
**Description**: Invalidate user session
```
Response (200):
{
  "message": "Logged out successfully"
}
```

---

## USER MANAGEMENT ENDPOINTS

### GET /users
**Roles**: Administrator, Manager
**Description**: List all users with pagination and filtering
```
Query Parameters:
- page: int (default: 1)
- pageSize: int (default: 50)
- roleId: int (optional)
- branchId: int (optional)
- status: string (optional) ['Active', 'Inactive', 'Suspended']

Response (200):
{
  "data": [
    {
      "userId": 1,
      "username": "john.doe",
      "email": "john.doe@novietech.com",
      "firstName": "John",
      "lastName": "Doe",
      "branchId": 5,
      "roles": ["SalesUser", "Cashier"],
      "status": "Active",
      "lastLoginAt": "2024-01-15T10:30:00Z"
    }
  ],
  "pagination": {
    "page": 1,
    "pageSize": 50,
    "totalRecords": 150,
    "totalPages": 3
  }
}
```

### POST /users
**Roles**: Administrator
**Description**: Create new user
```
Request:
{
  "username": "jane.smith",
  "email": "jane.smith@novietech.com",
  "password": "SecurePass123!",
  "firstName": "Jane",
  "lastName": "Smith",
  "employeeId": 45,
  "branchId": 5,
  "roleIds": [3, 4]
}

Response (201):
{
  "userId": 102,
  "username": "jane.smith",
  "email": "jane.smith@novietech.com",
  "firstName": "Jane",
  "lastName": "Smith",
  "branchId": 5,
  "roles": ["SalesUser", "Cashier"],
  "status": "Active"
}
```

### PUT /users/{userId}
**Roles**: Administrator, User (own profile only)
**Description**: Update user information
```
Request:
{
  "email": "newemail@novietech.com",
  "firstName": "Jane",
  "lastName": "Smith",
  "status": "Active"
}

Response (200): Updated user object
```

### GET /roles
**Roles**: Administrator, Manager
**Description**: List all available roles
```
Response (200):
{
  "data": [
    {
      "roleId": 1,
      "roleName": "Administrator",
      "roleCode": "ADMIN",
      "roleType": "System",
      "description": "Full system access",
      "status": "Active",
      "permissions": ["*"] // Wildcard for all permissions
    },
    {
      "roleId": 2,
      "roleName": "Sales User",
      "roleCode": "SALES_USER",
      "roleType": "System",
      "description": "POS terminal access",
      "permissions": [
        "Sales.Create",
        "Sales.Read",
        "Customer.Read",
        "Inventory.Read"
      ]
    }
  ]
}
```

### POST /roles
**Roles**: Administrator
**Description**: Create custom role
```
Request:
{
  "roleName": "Sales Manager",
  "roleCode": "SALES_MGR",
  "roleType": "Custom",
  "description": "Manages sales team and reports",
  "permissionIds": [5, 6, 7, 8]
}

Response (201): Created role object
```

---

## HRM MODULE ENDPOINTS

### GET /hrm/employees
**Roles**: HR Officer, Manager, Administrator
**Description**: List employees with organizational hierarchy filtering
```
Query Parameters:
- branchId: int (current user's branch if not specified)
- departmentId: int (optional)
- status: string (optional) ['Active', 'On Leave', 'Resigned']
- page: int (default: 1)

Response (200):
{
  "data": [
    {
      "employeeId": 1,
      "employeeCode": "EMP001",
      "firstName": "Rajesh",
      "lastName": "Kumar",
      "email": "rajesh@novietech.com",
      "phoneNumber": "9876543210",
      "dateOfBirth": "1990-01-15",
      "gender": "Male",
      "branchId": 5,
      "branchName": "Chennai Branch",
      "departmentId": 2,
      "departmentName": "Sales",
      "designationId": 3,
      "designationName": "Sales Executive",
      "joiningDate": "2022-03-10",
      "status": "Active"
    }
  ],
  "pagination": {...}
}
```

### POST /hrm/employees
**Roles**: HR Officer, Administrator
**Description**: Add new employee
```
Request:
{
  "employeeCode": "EMP102",
  "firstName": "Priya",
  "lastName": "Singh",
  "email": "priya.singh@novietech.com",
  "phoneNumber": "9123456789",
  "dateOfBirth": "1995-05-20",
  "gender": "Female",
  "branchId": 5,
  "departmentId": 2,
  "designationId": 3,
  "employmentType": "Permanent",
  "joiningDate": "2024-01-01",
  "reportingManagerId": 1,
  "salaryStructureId": 2
}

Response (201): Created employee object
```

### GET /hrm/employees/{employeeId}/family
**Roles**: Employee (own), HR Officer, Manager
**Description**: Get employee family information
```
Response (200):
{
  "employeeId": 1,
  "familyMembers": [
    {
      "familyMemberId": 1,
      "memberName": "Priya",
      "relationship": "Spouse",
      "dateOfBirth": "1992-05-15",
      "isDependent": true
    },
    {
      "familyMemberId": 2,
      "memberName": "Aditya",
      "relationship": "Child",
      "dateOfBirth": "2020-08-10",
      "isDependent": true
    }
  ]
}
```

### GET /hrm/employees/{employeeId}/education
**Roles**: Employee (own), HR Officer, Manager
**Description**: Get employee education history
```
Response (200):
{
  "employeeId": 1,
  "educationHistory": [
    {
      "educationId": 1,
      "institutionName": "IIT Chennai",
      "degree": "Bachelor of Technology",
      "field": "Computer Science",
      "graduationYear": 2016,
      "gradePercentage": 8.5
    }
  ]
}
```

### GET /hrm/leaves
**Roles**: Employee (own), Manager, HR Officer
**Description**: Get leave requests with filtering
```
Query Parameters:
- employeeId: int (optional, default: current user's employee ID)
- status: string (optional) ['Pending', 'Approved', 'Rejected']
- year: int (optional, default: current year)
- month: int (optional)

Response (200):
{
  "data": [
    {
      "leaveRequestId": 1,
      "employeeId": 1,
      "employeeName": "Rajesh Kumar",
      "leaveType": "Casual Leave",
      "startDate": "2024-02-01",
      "endDate": "2024-02-03",
      "totalDays": 3,
      "reason": "Personal reasons",
      "status": "Approved",
      "approvedBy": "Manager Name",
      "approvalDate": "2024-01-25"
    }
  ]
}
```

### POST /hrm/leaves
**Roles**: Employee, HR Officer
**Description**: Submit leave request
```
Request:
{
  "employeeId": 1,
  "leaveTypeId": 2,
  "startDate": "2024-02-10",
  "endDate": "2024-02-12",
  "reason": "Family commitment"
}

Response (201): Created leave request object
```

### POST /hrm/leaves/{leaveRequestId}/approve
**Roles**: Manager, HR Officer
**Description**: Approve leave request
```
Request:
{
  "approvalRemarks": "Approved"
}

Response (200): Updated leave request with status 'Approved'
```

### GET /hrm/attendance
**Roles**: Employee (own), Manager, HR Officer
**Description**: Get attendance records
```
Query Parameters:
- employeeId: int (optional)
- fromDate: date (required)
- toDate: date (required)
- branchId: int (optional)

Response (200):
{
  "data": [
    {
      "attendanceId": 1,
      "employeeId": 1,
      "employeeName": "Rajesh Kumar",
      "attendanceDate": "2024-01-15",
      "checkInTime": "09:00:00",
      "checkOutTime": "18:00:00",
      "status": "Present",
      "workingHours": 9
    }
  ]
}
```

### POST /hrm/salary-slips
**Roles**: HR Officer, Administrator
**Description**: Generate salary slip
```
Request:
{
  "employeeId": 1,
  "salaryMonth": "2024-01"
}

Response (201):
{
  "salarySlipId": 1,
  "employeeId": 1,
  "salaryMonth": "2024-01",
  "basicSalary": 50000,
  "totalEarnings": 55000,
  "totalDeductions": 5000,
  "netSalary": 50000,
  "status": "Draft"
}
```

### GET /hrm/kpi/{employeeId}
**Roles**: Employee (own), Manager, HR Officer
**Description**: Get employee KPI performance
```
Response (200):
{
  "employeeId": 1,
  "kpis": [
    {
      "employeeKPIId": 1,
      "kpiName": "Sales Target",
      "periodStart": "2024-01-01",
      "periodEnd": "2024-01-31",
      "targetValue": 500000,
      "achievedValue": 550000,
      "percentage": 110,
      "status": "Completed"
    }
  ]
}
```

---

## INVENTORY MODULE ENDPOINTS

### GET /inventory/products
**Roles**: All authenticated users (filtered by branch)
**Description**: List products with real-time stock
```
Query Parameters:
- categoryId: int (optional)
- brandId: int (optional)
- searchTerm: string (optional)
- page: int
- pageSize: int

Response (200):
{
  "data": [
    {
      "productId": 1,
      "productCode": "PROD001",
      "productName": "Dell Laptop",
      "brandName": "Dell",
      "categoryName": "Electronics",
      "sellingPrice": 50000,
      "costPrice": 40000,
      "barCode": "8901234567890",
      "stock": {
        "currentQuantity": 25,
        "reservedQuantity": 5,
        "availableQuantity": 20
      },
      "depotStock": {
        "depotQuantity": 100,
        "availableQuantity": 95
      },
      "nationalStock": {
        "totalQuantity": 500,
        "availableQuantity": 480
      },
      "reorderLevel": 10,
      "status": "Active"
    }
  ]
}
```

### GET /inventory/products/{productId}
**Description**: Get detailed product information
```
Response (200):
{
  "productId": 1,
  "productCode": "PROD001",
  "productName": "Dell Laptop",
  "specifications": [
    {"key": "Processor", "value": "Intel i7"},
    {"key": "RAM", "value": "16GB"}
  ],
  "pricing": {...},
  "stock": {...}
}
```

### POST /inventory/products
**Roles**: Administrator, Inventory Manager
**Description**: Create new product
```
Request:
{
  "productCode": "PROD102",
  "productName": "HP Printer",
  "brandId": 2,
  "categoryId": 3,
  "subCategoryId": 5,
  "costPrice": 15000,
  "sellingPrice": 18000,
  "reorderLevel": 5,
  "reorderQuantity": 20,
  "specifications": [
    {"key": "Type", "value": "Inkjet"}
  ]
}

Response (201): Created product object
```

### GET /inventory/stock/branch/{branchId}
**Roles**: Inventory Staff, Manager
**Description**: Get stock summary for branch
```
Response (200):
{
  "branchId": 5,
  "branchName": "Chennai Branch",
  "totalSKUs": 1250,
  "lowStockItems": 45,
  "outOfStockItems": 8,
  "totalStockValue": 2500000,
  "stock": [...]
}
```

### GET /inventory/stock/depot/{depotId}
**Roles**: Manager, Administrator
**Description**: Get depot stock overview
```
Response (200):
{
  "depotId": 2,
  "depotName": "Chennai Depot",
  "totalQuantity": 10000,
  "reservedQuantity": 500,
  "availableQuantity": 9500,
  "topMovingProducts": [...]
}
```

### GET /inventory/stock/national
**Roles**: Administrator, Regional Manager
**Description**: Get national stock overview
```
Response (200):
{
  "totalQuantity": 50000,
  "reservedQuantity": 2000,
  "availableQuantity": 48000,
  "byDepot": [
    {
      "depotName": "Chennai Depot",
      "quantity": 10000
    }
  ]
}
```

### POST /inventory/stock/transfer
**Roles**: Inventory Manager
**Description**: Transfer stock between branches/depots
```
Request:
{
  "productId": 1,
  "fromBranchId": 5,
  "toBranchId": 6,
  "quantity": 50,
  "reason": "Stock rebalancing"
}

Response (201):
{
  "transactionId": 1,
  "productId": 1,
  "transactionType": "Transfer",
  "quantity": 50,
  "status": "Completed"
}
```

### GET /inventory/reports/stock
**Roles**: Manager, Administrator
**Description**: Generate stock report
```
Query Parameters:
- reportType: string ['DetailedStock', 'LowStock', 'OutOfStock', 'MovementAnalysis']
- branchId: int (optional)
- depotId: int (optional)
- format: string (default: 'json') ['json', 'excel', 'pdf']

Response (200):
{
  "reportType": "LowStock",
  "generatedAt": "2024-01-15T10:30:00Z",
  "items": [...]
}
```

---

## SALES MODULE ENDPOINTS

### POST /sales/orders
**Roles**: Sales User, POS Terminal
**Description**: Create sales order
```
Request:
{
  "customerId": 10,
  "branchId": 5,
  "salesUserId": 1,
  "items": [
    {
      "productId": 1,
      "quantity": 2,
      "unitPrice": 50000,
      "discount": 5000
    },
    {
      "productId": 2,
      "quantity": 5,
      "unitPrice": 1000,
      "discount": 0
    }
  ],
  "notes": "Customer order"
}

Response (201):
{
  "salesOrderId": 1,
  "salesOrderNo": "SO-20240115-001",
  "orderDate": "2024-01-15",
  "customerId": 10,
  "items": [...]
}
```

### POST /sales/invoices
**Roles**: Sales User, POS Terminal
**Description**: Generate sales invoice from order
```
Request:
{
  "salesOrderId": 1,
  "invoiceDate": "2024-01-15"
}

Response (201):
{
  "invoiceId": 1,
  "invoiceNo": "INV-20240115-001",
  "customerId": 10,
  "items": [...],
  "totalAmount": 100000,
  "paymentStatus": "Pending"
}
```

### POST /sales/payments
**Roles**: Sales User, Cashier
**Description**: Record payment for invoice
```
Request:
{
  "invoiceId": 1,
  "paymentMethod": "Cash",
  "paymentAmount": 100000,
  "paymentDate": "2024-01-15"
}

Response (201):
{
  "paymentId": 1,
  "paymentNo": "PAY-20240115-001",
  "invoiceId": 1,
  "paymentMethod": "Cash",
  "paymentAmount": 100000,
  "status": "Completed"
}
```

### GET /sales/invoices
**Roles**: Sales User, Manager, Accountant
**Description**: List sales invoices
```
Query Parameters:
- branchId: int (optional)
- customerId: int (optional)
- paymentStatus: string (optional) ['Pending', 'PartiallyPaid', 'Paid']
- fromDate: date (optional)
- toDate: date (optional)
- page: int

Response (200):
{
  "data": [
    {
      "invoiceId": 1,
      "invoiceNo": "INV-20240115-001",
      "customerId": 10,
      "customerName": "ABC Trading",
      "invoiceDate": "2024-01-15",
      "totalAmount": 100000,
      "paidAmount": 50000,
      "paymentStatus": "PartiallyPaid",
      "items": [...]
    }
  ],
  "pagination": {...}
}
```

### POST /sales/collections
**Roles**: Sales User, Collection Officer
**Description**: Record collection from customer
```
Request:
{
  "customerId": 10,
  "collectionAmount": 50000,
  "collectionDate": "2024-01-15",
  "collectionType": "PartialCollection"
}

Response (201):
{
  "collectionId": 1,
  "collectionNo": "COL-20240115-001",
  "customerId": 10,
  "collectionAmount": 50000,
  "pendingAmount": 50000
}
```

### GET /sales/reports
**Roles**: Manager, Administrator, Sales User
**Description**: Generate sales reports
```
Query Parameters:
- reportType: string ['DailySalesReport', 'MonthlySalesReport', 'SalesAnalysis', 'TopProducts', 'CustomerWiseSales']
- fromDate: date
- toDate: date
- branchId: int (optional)
- format: string ['json', 'excel', 'pdf']

Response (200): Report data
```

---

## CUSTOMER MODULE ENDPOINTS

### GET /customers
**Roles**: Sales User, Manager, Accountant
**Description**: List customers
```
Query Parameters:
- searchTerm: string (optional)
- customerType: string (optional)
- branchId: int (optional)
- status: string (optional)
- page: int

Response (200):
{
  "data": [
    {
      "customerId": 10,
      "customerCode": "CUST001",
      "customerName": "ABC Trading",
      "email": "abc@example.com",
      "phoneNumber": "9876543210",
      "customerType": "Wholesale",
      "creditLimit": 500000,
      "availableCredit": 200000,
      "totalOutstanding": 300000,
      "status": "Active"
    }
  ],
  "pagination": {...}
}
```

### POST /customers
**Roles**: Sales User, Manager
**Description**: Add new customer
```
Request:
{
  "customerCode": "CUST102",
  "customerName": "XYZ Retail",
  "email": "xyz@example.com",
  "phoneNumber": "9123456789",
  "customerType": "Retail",
  "billingAddress": "123 Main Street",
  "city": "Chennai",
  "state": "Tamil Nadu",
  "pinCode": "600001",
  "creditLimit": 200000
}

Response (201): Created customer object
```

### GET /customers/{customerId}
**Description**: Get customer details
```
Response (200):
{
  "customerId": 10,
  "customerCode": "CUST001",
  "customerName": "ABC Trading",
  "contacts": [...],
  "creditLimit": 500000,
  "availableCredit": 200000,
  "recentTransactions": [...]
}
```

### GET /customers/{customerId}/invoices
**Description**: Get customer invoices
```
Query Parameters:
- status: string (optional)
- page: int

Response (200):
{
  "data": [
    {
      "invoiceId": 1,
      "invoiceNo": "INV-001",
      "invoiceDate": "2024-01-15",
      "totalAmount": 100000,
      "paidAmount": 50000,
      "outstandingAmount": 50000,
      "paymentStatus": "PartiallyPaid"
    }
  ]
}
```

---

## ACCOUNTING MODULE ENDPOINTS

### POST /accounting/vouchers
**Roles**: Accountant, Administrator
**Description**: Create journal voucher
```
Request:
{
  "voucherTypeId": 1,
  "voucherDate": "2024-01-15",
  "branchId": 5,
  "description": "Salary disbursement",
  "entries": [
    {
      "ledgerId": 1,
      "subLedgerId": 5,
      "entryType": "Debit",
      "amount": 500000
    },
    {
      "ledgerId": 2,
      "entryType": "Credit",
      "amount": 500000
    }
  ]
}

Response (201): Created voucher object
```

### GET /accounting/ledgers
**Roles**: Accountant, Administrator, Manager
**Description**: List ledgers
```
Query Parameters:
- ledgerGroupId: int (optional)
- ledgerType: string (optional)
- page: int

Response (200):
{
  "data": [
    {
      "ledgerId": 1,
      "ledgerCode": "1001",
      "ledgerName": "Cash",
      "ledgerGroup": "Asset",
      "openingBalance": 100000,
      "currentBalance": 250000
    }
  ]
}
```

### GET /accounting/ledger-balance/{ledgerId}
**Description**: Get ledger balance for period
```
Query Parameters:
- fromDate: date (required)
- toDate: date (required)

Response (200):
{
  "ledgerId": 1,
  "ledgerName": "Cash",
  "openingBalance": 100000,
  "totalDebit": 500000,
  "totalCredit": 350000,
  "closingBalance": 250000
}
```

### GET /accounting/reports/trial-balance
**Roles**: Accountant, Administrator
**Description**: Generate trial balance
```
Query Parameters:
- asOfDate: date (required)
- branchId: int (optional)

Response (200):
{
  "asOfDate": "2024-01-31",
  "ledgers": [...],
  "totalDebit": 5000000,
  "totalCredit": 5000000,
  "isBalanced": true
}
```

---

## DASHBOARD ENDPOINTS

### GET /dashboard/sales-kpi
**Roles**: All authenticated users
**Description**: Get sales KPI for user's scope
```
Query Parameters:
- period: string ['today', 'week', 'month', 'quarter', 'year']

Response (200):
{
  "totalSales": 500000,
  "totalInvoices": 25,
  "pendingCollections": 150000,
  "topProducts": [...]
}
```

### GET /dashboard/inventory-status
**Roles**: Inventory Staff, Manager
**Description**: Get real-time inventory status
```
Response (200):
{
  "branchStock": {
    "totalItems": 5000,
    "lowStockItems": 45,
    "outOfStockItems": 8
  },
  "depotStock": {
    "totalItems": 50000
  },
  "nationalStock": {
    "totalItems": 150000
  },
  "criticalItems": [...]
}
```

### GET /dashboard/hr-overview
**Roles**: HR Officer, Manager
**Description**: Get HR metrics
```
Response (200):
{
  "totalEmployees": 250,
  "presentToday": 230,
  "onLeaveToday": 10,
  "absentToday": 10,
  "pendingLeaveRequests": 5,
  "upcomingRetirements": 2
}
```

---

## NOTIFICATIONS ENDPOINTS

### GET /notifications
**Roles**: All authenticated users
**Description**: Get user notifications (role-filtered)
```
Query Parameters:
- limit: int (default: 20)
- unreadOnly: boolean (default: false)

Response (200):
{
  "unreadCount": 5,
  "notifications": [
    {
      "notificationId": 1,
      "type": "LowStock",
      "message": "Product XYZ stock is below reorder level",
      "createdAt": "2024-01-15T10:30:00Z",
      "isRead": false
    }
  ]
}
```

### POST /notifications/{notificationId}/read
**Description**: Mark notification as read

---

## ERROR HANDLING

### Standard Error Response
```json
{
  "error": {
    "code": "VALIDATION_ERROR",
    "message": "Request validation failed",
    "details": [
      {
        "field": "email",
        "message": "Invalid email format"
      }
    ]
  }
}
```

### HTTP Status Codes
- `200 OK` - Successful request
- `201 Created` - Resource created
- `204 No Content` - Successful request with no content
- `400 Bad Request` - Invalid request data
- `401 Unauthorized` - Authentication required
- `403 Forbidden` - Insufficient permissions
- `404 Not Found` - Resource not found
- `409 Conflict` - Business logic violation
- `429 Too Many Requests` - Rate limit exceeded
- `500 Internal Server Error` - Server error
- `503 Service Unavailable` - Service temporarily unavailable

---

## API SECURITY LAYER

### Authentication Flow
```
1. User submits credentials
   ↓
2. Server validates and generates JWT token
   ↓
3. Client includes token in Authorization header
   ↓
4. Server validates token on each request
   ↓
5. Token refresh mechanism for extended sessions
```

### Authorization Layer
```
REQUEST → API Gateway
   ↓
   ├─ Token Validation
   ├─ Role Check
   ├─ Permission Validation
   ├─ Organizational Hierarchy Check
   └─ Data Scope Filtering
   ↓
SERVICE LAYER
   ↓
RESPONSE
```

### Data Security
- **Row-Level Security**: Filters data by user's branch and role
- **Column-Level Security**: Sensitive fields removed based on role
- **Audit Trail**: All modifications logged with user and timestamp
- **Encryption**: Sensitive data encrypted in transit and at rest

### Rate Limiting
- **Per User**: 1000 requests/hour
- **Per IP**: 5000 requests/hour
- **Burst**: 50 requests/second

### CORS Policy
```
Allowed Origins: novietech.com, *.novietech.com
Methods: GET, POST, PUT, DELETE
Headers: Content-Type, Authorization
Credentials: Include
```

