# Role-Based Access Control (RBAC) Matrix

## System Roles Overview

The system uses a hierarchical role structure combined with permission-based access control. Roles can be assigned at system-wide or branch level.

---

## System-Wide Roles

### 1. Administrator
**Purpose**: Full system access and configuration
**Scope**: All branches and data

**Permissions**:
- `System.Config.*` - All system configuration
- `User.Manage.*` - Create, read, update, delete users
- `Role.Manage.*` - Create, read, update, delete roles
- `Permission.Manage.*` - Manage permissions
- `*.Create`, `*.Read`, `*.Update`, `*.Delete` - All modules

**Restrictions**: None

**Dashboard Access**: System-wide analytics and reports

---

### 2. Regional Manager
**Purpose**: Oversee operations across assigned region
**Scope**: Assigned region and all depots/branches within

**Permissions**:
- `HRM.Read`, `HRM.Update` - Employee management
- `Inventory.Read`, `Inventory.Update` - Stock management
- `Sales.Read`, `Sales.Update` - Sales operations
- `Accounting.Read` - View financial reports
- `User.Read` - View users in region
- `Dashboard.RegionalView` - Regional dashboard access
- `Reports.Regional.*` - Regional reporting

**Restrictions**:
- Cannot create/delete employees
- Cannot modify accounting entries
- Cannot access other regions
- Cannot manage system-wide settings

**Dashboard Access**: Regional performance metrics, branch comparisons

---

### 3. Depot Manager
**Purpose**: Manage depot-level inventory and operations
**Scope**: Assigned depot and its branches

**Permissions**:
- `Inventory.Create`, `Inventory.Read`, `Inventory.Update` - Depot stock management
- `Inventory.Transfer.Create` - Stock transfers between branches
- `Sales.Read` - View sales from assigned branches
- `HRM.Read` - View employees in depot
- `Dashboard.DepotView` - Depot dashboard
- `Reports.Depot.*` - Depot-level reports

**Restrictions**:
- Cannot modify product master
- Cannot delete inventory transactions
- Cannot access other depots
- Cannot process payments
- Cannot access accounting

**Dashboard Access**: Depot stock levels, transfer orders, branch performance

---

### 4. Branch Manager
**Purpose**: Manage branch-level operations
**Scope**: Assigned branch only

**Permissions**:
- `HRM.Create`, `HRM.Read`, `HRM.Update` - Employee management
- `Inventory.Read` - View stock
- `Sales.Read`, `Sales.Update` - Sales orders and invoices
- `Customer.Read`, `Customer.Update` - Customer management
- `Dashboard.BranchView` - Branch dashboard
- `Reports.Branch.*` - Branch-level reports
- `User.ManageBranch.*` - Manage branch-level users
- `Attendance.Approve` - Approve leave requests
- `Payroll.View` - View salary information

**Restrictions**:
- Cannot modify product or inventory master
- Cannot create customer or product masters
- Cannot access accounting
- Cannot approve loans
- Limited to assigned branch data only

**Dashboard Access**: Daily sales, branch inventory, employee metrics

---

### 5. Sales User (POS Terminal)
**Purpose**: Complete point-of-sale operations
**Scope**: Assigned branch POS terminal only

**Permissions**:
- `Sales.Order.Create`, `Sales.Order.Read` - Create and view sales orders
- `Sales.Invoice.Create`, `Sales.Invoice.Read` - Generate invoices
- `Sales.Payment.Create` - Record payments (immediate payment)
- `Customer.Read`, `Customer.Create` - Search/add customers at POS
- `Inventory.Read` - View product availability (read-only)
- `Dashboard.POSView` - Quick summary dashboard
- `Reports.Receipt.Print` - Print receipts and invoices

**Restrictions**:
- Can only see products and customers
- Cannot modify inventory
- Cannot access collections for deferred payments
- Cannot modify invoices after creation
- Cannot access any module except POS
- Cannot view reports
- Terminal locked to assigned branch

**Actions**:
- Product search by barcode or name
- Add customers
- Create carts and checkout
- Select payment methods
- Print receipts

---

### 6. Cashier
**Purpose**: Handle cash transactions and collections
**Scope**: Assigned branch

**Permissions**:
- `Sales.Payment.Create`, `Sales.Payment.Read` - Process payments
- `Sales.Collection.Create`, `Sales.Collection.Read` - Record collections
- `Sales.Invoice.Read` - View invoices
- `Customer.Read` - View customer information
- `Cash.Report.View` - View cash transaction report
- `Reports.PaymentReceipt.Print` - Print payment receipts

**Restrictions**:
- Cannot create sales orders or invoices
- Cannot modify customer credit limits
- Cannot view pending payments created by others
- Limited to assigned branch

**Dashboard Access**: Cash summary, outstanding collections

---

### 7. HR Officer
**Purpose**: Human resource management
**Scope**: Assigned branch employees (can be regional)

**Permissions**:
- `HRM.Employee.Create`, `HRM.Employee.Read`, `HRM.Employee.Update` - Employee master
- `HRM.Family.Read`, `HRM.Family.Update` - Family information
- `HRM.Education.Read`, `HRM.Education.Update` - Education history
- `HRM.Leave.Manage.*` - Approve/manage leave requests
- `HRM.Attendance.Read` - View attendance records
- `HRM.Salary.Read` - View salary structure (not amounts)
- `HRM.Loan.Manage.*` - Approve/manage loans
- `HRM.PF.Read` - View PF contributions
- `HRM.KPI.Create`, `HRM.KPI.Read`, `HRM.KPI.Update` - KPI management
- `Reports.HRM.*` - HR reports
- `Dashboard.HRView` - HR dashboard

**Restrictions**:
- Cannot delete employees
- Cannot modify salary structure
- Cannot process payroll
- Cannot access other branches (unless regional)
- Cannot access accounting
- Cannot access sales

**Dashboard Access**: Leave summary, attendance tracking, KPI overview

---

### 8. Accountant
**Purpose**: Accounting and financial management
**Scope**: Assigned branch (can be regional)

**Permissions**:
- `Accounting.Voucher.Create`, `Accounting.Voucher.Read`, `Accounting.Voucher.Update` - Journal entries
- `Accounting.Ledger.Read`, `Accounting.Ledger.Update` - Ledger management
- `Accounting.BankReconciliation.Create` - Bank reconciliation
- `Reports.Accounting.*` - Financial reports (Trial Balance, Ledger, etc.)
- `Reports.CustomerLedger.View` - Customer-wise accounting
- `Reports.EmployeeLedger.View` - Employee-wise accounting
- `Accounting.PostVouchers` - Post approved vouchers
- `Accounting.ApproveVouchers` - Approve vouchers

**Restrictions**:
- Cannot modify sales or purchase orders
- Cannot delete accounting entries (marked as reversed instead)
- Cannot access HR module
- Cannot access inventory (except reporting)
- Cannot access user management

**Dashboard Access**: Accounting summary, pending vouchers, financial overview

---

### 9. Inventory Manager
**Purpose**: Inventory and stock management
**Scope**: Assigned branch or region (hierarchical)

**Permissions**:
- `Inventory.Product.Create`, `Inventory.Product.Read`, `Inventory.Product.Update` - Product master
- `Inventory.Brand.Manage.*` - Brand management
- `Inventory.Category.Manage.*` - Category and sub-category
- `Inventory.Stock.Create`, `Inventory.Stock.Read`, `Inventory.Stock.Update` - Stock adjustments
- `Inventory.Stock.Transfer.Create` - Stock transfers
- `Inventory.Reports.*` - Inventory reports
- `Dashboard.InventoryView` - Inventory dashboard
- `Inventory.DepotStock.Read` - View depot stock
- `Inventory.NationalStock.Read` - View national stock

**Restrictions**:
- Cannot delete products (marked as inactive)
- Cannot modify costing
- Cannot access sales or accounting
- Cannot access HR

**Dashboard Access**: Stock levels, low stock alerts, movement analysis

---

### 10. Finance Manager
**Purpose**: Financial planning and reporting
**Scope**: Regional or branch level

**Permissions**:
- `Accounting.Reports.Advanced.*` - Advanced financial reports
- `Sales.Reports.Financial.*` - Sales-related financial analysis
- `Inventory.Reports.Valuation.*` - Inventory valuation reports
- `HRM.Payroll.Read` - View payroll summary
- `Reports.Reconciliation.View` - Reconciliation reports
- `Dashboard.FinanceView` - Finance dashboard

**Restrictions**:
- Read-only access to most modules
- Cannot create transactions
- Cannot modify accounting entries
- Cannot access user management

**Dashboard Access**: Financial KPIs, cash flow, variance analysis

---

## Branch-Level Roles (Custom)

Organizations can create custom roles at the branch level with specific permission combinations for unique business needs.

**Example Custom Roles**:
- **Team Lead**: Manages sales team, approves discounts, cannot process payments
- **Quality Manager**: Read-only access to all modules, approve quality-related KPIs
- **Logistics Coordinator**: Transfer orders, inventory reports, delivery tracking

---

## Module Permission Matrix

| Permission | Admin | RegMgr | DepotMgr | BrMgr | Sales | HR | Acct | Inv | Fin |
|-----------|:---:|:---:|:---:|:---:|:---:|:---:|:---:|:---:|:---:|
| **HRM** |
| Employee.Create | ✓ | ✓ | ✗ | ✓ | ✗ | ✓ | ✗ | ✗ | ✗ |
| Employee.Read | ✓ | ✓ | ✓ | ✓ | ✗ | ✓ | ✗ | ✗ | ✗ |
| Employee.Update | ✓ | ✓ | ✗ | ✓ | ✗ | ✓ | ✗ | ✗ | ✗ |
| Employee.Delete | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ |
| Leave.Manage | ✓ | ✓ | ✗ | ✓ | ✗ | ✓ | ✗ | ✗ | ✗ |
| Attendance.Read | ✓ | ✓ | ✗ | ✓ | ✗ | ✓ | ✗ | ✗ | ✗ |
| Salary.Read | ✓ | ✓ | ✗ | ✓ | ✗ | ✓ | ✗ | ✗ | ✓ |
| Salary.Process | ✓ | ✗ | ✗ | ✗ | ✗ | ✓ | ✗ | ✗ | ✗ |
| Loan.Manage | ✓ | ✓ | ✗ | ✗ | ✗ | ✓ | ✗ | ✗ | ✗ |
| KPI.Manage | ✓ | ✓ | ✗ | ✓ | ✗ | ✓ | ✗ | ✗ | ✗ |
| **Inventory** |
| Product.Create | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | ✓ | ✗ |
| Product.Read | ✓ | ✓ | ✓ | ✓ | ✓ | ✗ | ✗ | ✓ | ✗ |
| Product.Update | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | ✓ | ✗ |
| Stock.Adjust | ✓ | ✓ | ✓ | ✗ | ✗ | ✗ | ✗ | ✓ | ✗ |
| Stock.Transfer | ✓ | ✓ | ✓ | ✗ | ✗ | ✗ | ✗ | ✓ | ✗ |
| Stock.Read | ✓ | ✓ | ✓ | ✓ | ✓ | ✗ | ✗ | ✓ | ✗ |
| **Sales** |
| Order.Create | ✓ | ✓ | ✗ | ✓ | ✓ | ✗ | ✗ | ✗ | ✗ |
| Order.Read | ✓ | ✓ | ✗ | ✓ | ✓ | ✗ | ✗ | ✗ | ✓ |
| Order.Update | ✓ | ✓ | ✗ | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ |
| Invoice.Create | ✓ | ✓ | ✗ | ✓ | ✓ | ✗ | ✗ | ✗ | ✗ |
| Invoice.Read | ✓ | ✓ | ✗ | ✓ | ✓ | ✗ | ✓ | ✗ | ✓ |
| Payment.Create | ✓ | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ |
| Payment.Process | ✓ | ✓ | ✗ | ✓ | ✓ (Cash only) | ✗ | ✗ | ✗ | ✗ |
| Collection.Manage | ✓ | ✓ | ✗ | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ |
| **Customer** |
| Master.Create | ✓ | ✓ | ✗ | ✓ | ✓ | ✗ | ✗ | ✗ | ✗ |
| Master.Read | ✓ | ✓ | ✗ | ✓ | ✓ | ✗ | ✗ | ✗ | ✓ |
| Master.Update | ✓ | ✓ | ✗ | ✓ | ✓ | ✗ | ✗ | ✗ | ✗ |
| Ledger.Read | ✓ | ✓ | ✗ | ✓ | ✗ | ✗ | ✓ | ✗ | ✓ |
| **Accounting** |
| Voucher.Create | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ | ✓ | ✗ | ✗ |
| Voucher.Read | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ | ✓ | ✗ | ✓ |
| Voucher.Post | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ | ✓ | ✗ | ✗ |
| Ledger.Setup | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ | ✓ | ✗ | ✗ |
| Ledger.Read | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ | ✓ | ✗ | ✓ |
| Reports.All | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ | ✓ | ✗ | ✓ |
| **User Management** |
| User.Create | ✓ | ✗ | ✗ | ✓ (Branch only) | ✗ | ✗ | ✗ | ✗ | ✗ |
| User.Manage | ✓ | ✗ | ✗ | ✓ (Branch only) | ✗ | ✗ | ✗ | ✗ | ✗ |
| Role.Manage | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ |
| Permission.Manage | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ |

---

## Data Scoping Rules

### Organizational Hierarchy-Based Filtering

**Rule 1: Zone Manager**
- Can only access data from their assigned zone and all subordinate regions

**Rule 2: Region Manager**
- Can only access data from their assigned region and all subordinate depots

**Rule 3: Depot Manager**
- Can only access data from their assigned depot and its branches

**Rule 4: Branch Manager/Staff**
- Can only access data from their assigned branch

**Rule 5: Multi-Region Users**
- If a user has permissions across multiple regions, data is filtered to show only accessible regions

### Query Filter Implementation

All API queries automatically filter data:
```sql
WHERE BranchId IN (SELECT BranchId FROM UserBranchAccess WHERE UserId = @UserId)
  AND (OrganizationalLevel <= UserOrganizationalLevel)
```

---

## Sensitive Data Masking by Role

### Employee Salary
- **Visible to**: Employee (own only), HR Officer, Finance Manager
- **Masked for**: Other roles

### Customer Credit Limit
- **Visible to**: Accountant, Finance Manager, Branch Manager
- **Masked for**: Sales User, Cashier

### Employee PF Balance
- **Visible to**: Employee (own only), HR Officer
- **Masked for**: Other roles

### Customer Payment History
- **Visible to**: Accountant, Finance Manager, Collections Officer
- **Masked for**: Sales User (show pending amount only)

---

## Permission Combination Restrictions

### Conflicting Permissions
Certain permissions cannot be assigned together to maintain business rules:

1. **Cannot combine**: `Voucher.Create` + `Voucher.Post`
   - Reason: Separation of duties for accounting entries

2. **Cannot combine**: `Employee.Delete` with anything except Admin
   - Reason: Only administrators can delete employees

3. **Cannot combine**: `Payroll.Process` with `Payroll.Approve`
   - Reason: Separation of duties

4. **Cannot combine**: `Discount.Unlimited` + `Sales.User`
   - Reason: POS users limited to predefined discount percentages

---

## Dynamic Role Assignment Based on Context

### Temporary Escalation
```
Example: During leave season, temporary HR officers can be assigned
to manage pending leave approvals. Assignment expires automatically
on specified date.
```

### Manager-Based Assignment
```
Example: When an employee becomes a manager, their role automatically
upgrades to Branch Manager with permission scoping to their branch.
```

---

## Audit Trail for Permission Changes

Every permission or role assignment change is logged:

```sql
INSERT INTO AuditLog
VALUES (UserId, 'UserRole', UserId, 'UPDATE', 
        'OldRoles: Admin', 'NewRoles: Branch Manager', GETUTCDATE(), AssignedBy)
```

## API Route Guards Implementation

```typescript
// auth.guard.ts
canActivate(route: ActivatedRouteSnapshot): Observable<boolean> {
  return this.store.select(selectUserRoles).pipe(
    map(roles => {
      const requiredRoles = route.data['roles'];
      return requiredRoles ? requiredRoles.some(r => roles.includes(r)) : true;
    })
  );
}

// permission.guard.ts
canActivate(route: ActivatedRouteSnapshot): Observable<boolean> {
  return this.store.select(selectUserPermissions).pipe(
    map(permissions => {
      const required = route.data['permissions'];
      return required ? required.some(p => permissions.includes(p)) : true;
    })
  );
}

// data-scope.guard.ts
canActivate(): Observable<boolean> {
  return this.store.select(selectUserOrgScope).pipe(
    map(scope => {
      // Validate route parameter (e.g., branchId) is within user's scope
      return this.isInUserScope(route.params['branchId'], scope);
    })
  );
}
```

