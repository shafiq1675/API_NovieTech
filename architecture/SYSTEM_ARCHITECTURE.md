# System Architecture Overview

## High-Level System Architecture

```
┌─────────────────────────────────────────────────────────────────────┐
│                         CLIENT TIER                                 │
├─────────────────────────────────────────────────────────────────────┤
│                                                                       │
│  ┌──────────────────────┐         ┌──────────────────────┐          │
│  │   POS TERMINAL       │         │   ERP BACKEND        │          │
│  │   Single Page App    │         │   Multi-Module       │          │
│  │                      │         │                      │          │
│  │  • Product Select    │         │  • HRM               │          │
│  │  • Customer Mgmt     │         │  • Inventory         │          │
│  │  • Invoicing         │         │  • Sales             │          │
│  │  • Payments          │         │  • Customer          │          │
│  │  • Real-time Dash    │         │  • Accounting        │          │
│  │                      │         │  • User Mgmt         │          │
│  └──────────────────────┘         └──────────────────────┘          │
│         (Angular)                         (Angular)                  │
│                                                                       │
└─────────────────────────────────────────────────────────────────────┘
                                    ▼
┌─────────────────────────────────────────────────────────────────────┐
│                      API GATEWAY TIER                               │
│  (Authentication, Rate Limiting, CORS, Request Logging)            │
├─────────────────────────────────────────────────────────────────────┤
│                   RESTful API Endpoints                             │
│        (.NET Core 8+ | Role-based Filtering | JWT Auth)            │
└─────────────────────────────────────────────────────────────────────┘
                                    ▼
┌─────────────────────────────────────────────────────────────────────┐
│                   APPLICATION TIER                                  │
├─────────────────────────────────────────────────────────────────────┤
│                                                                       │
│  ┌──────────┐  ┌──────────┐  ┌──────────┐  ┌──────────┐            │
│  │  HRM     │  │Inventory │  │ Sales    │  │Customer  │            │
│  │Service   │  │ Service  │  │ Service  │  │ Service  │            │
│  └──────────┘  └──────────┘  └──────────┘  └──────────┘            │
│                                                                       │
│  ┌──────────┐  ┌──────────┐  ┌──────────┐                           │
│  │Accounting│  │  User    │  │ Notif.   │                           │
│  │ Service  │  │ Service  │  │ Service  │                           │
│  └──────────┘  └──────────┘  └──────────┘                           │
│                                                                       │
│  ┌────────────────────────────────────────────────────────────┐    │
│  │         Cross-Cutting Concerns                             │    │
│  │  • Authentication & Authorization (RBAC)                  │    │
│  │  • Date/Time Service (Timezone handling)                  │    │
│  │  • Utility Helpers (Calculations, Validations)            │    │
│  │  • Logging & Monitoring                                   │    │
│  └────────────────────────────────────────────────────────────┘    │
│                                                                       │
└─────────────────────────────────────────────────────────────────────┘
                                    ▼
┌─────────────────────────────────────────────────────────────────────┐
│                      DATA ACCESS TIER                               │
├─────────────────────────────────────────────────────────────────────┤
│          Entity Framework Core | Repository Pattern                 │
│            (Lazy Loading Disabled for Efficiency)                   │
└─────────────────────────────────────────────────────────────────────┘
                                    ▼
┌─────────────────────────────────────────────────────────────────────┐
│                      DATABASE TIER                                  │
├─────────────────────────────────────────────────────────────────────┤
│                    MSSQL Server (2019+)                             │
│                                                                       │
│  • HRM Database Schema                                              │
│  • Inventory Database Schema                                        │
│  • Sales Database Schema                                            │
│  • Customer Database Schema                                         │
│  • Accounting Database Schema                                       │
│  • User & Security Schema                                           │
│                                                                       │
└─────────────────────────────────────────────────────────────────────┘
```

## Module Interaction Diagram

```
                          ┌─────────────────────┐
                          │   USER MANAGEMENT   │
                          │   (RBAC Core)       │
                          └──────────┬──────────┘
                                     │
                ┌────────────────────┼────────────────────┐
                │                    │                    │
                ▼                    ▼                    ▼
        ┌─────────────┐      ┌─────────────┐      ┌──────────────┐
        │    HRM      │      │  INVENTORY  │      │    SALES     │
        │  Module     │      │   Module    │      │   Module     │
        ├─────────────┤      ├─────────────┤      ├──────────────┤
        │ • Employee  │      │ • Brand     │      │ • Orders     │
        │ • Leave     │      │ • Category  │      │ • Invoices   │
        │ • Salary    │      │ • Product   │      │ • Payments   │
        │ • Loan      │      │ • Stock     │      │ • Collections│
        │ • PF/GF     │      │ • Reports   │      │ • Reports    │
        │ • KPI       │      │             │      │              │
        └────────┬────┘      └────┬────────┘      └──────┬───────┘
                 │                │                      │
                 │                └──────────┬───────────┘
                 │                           │
                 │        ┌──────────────────┘
                 │        │
                 ▼        ▼
        ┌─────────────────────────┐         ┌──────────────┐
        │  CUSTOMER MANAGEMENT    │         │  ACCOUNTING  │
        │     Module              │         │   Module     │
        ├─────────────────────────┤         ├──────────────┤
        │ • Master Data           │         │ • Ledgers    │
        │ • History & Relations   │         │ • Vouchers   │
        │ • Integration Points    │         │ • Reports    │
        │ • Ledger (Employee)     │         │ • Cash Flow  │
        └─────────────────────────┘         └──────────────┘
```

## POS Terminal Workflow (Single-Page Architecture)

```
POS TERMINAL USER JOURNEY
═══════════════════════════════════════════════════════════════

USER LOGS IN
    │
    └─► UNIFIED POS WORKSPACE LOADS
         │
         ├─► Dashboard Panel (Right Sidebar)
         │   • Customer Info
         │   • Stock Availability
         │   • Promotions/Discounts
         │   • Real-time Updates
         │
         ├─► Main Sales Area (Center)
         │   • Quick Product Search
         │   • Dynamic Cart
         │   • Quantity Input
         │   • Inline Discounts
         │   • Dynamic Total Calculation
         │
         ├─► Payment Module (Bottom)
         │   • Multiple Payment Methods
         │   • Immediate vs Deferred
         │   • Print Invoice
         │   • Receipt Generation
         │
         ├─► Customer Selection Modal
         │   • Overlay (No Navigation)
         │   • Quick Search/Add
         │   • Modal Close Returns to Cart
         │
         └─► ALL OPERATIONS WITHOUT PAGE NAVIGATION
             (Modals, Side Panels, Dynamic Updates)
```

## ERP Backend Workflow (Multi-Module Navigation)

```
ERP BACKEND USER JOURNEY
═════════════════════════════════════════════════════════════

USER LOGS IN
    │
    └─► DASHBOARD (Module Hub)
         │
         ├─► HRM Module
         │   ├─ Employee Master
         │   ├─ Leave Management
         │   ├─ Attendance
         │   ├─ Salary Processing
         │   └─ KPI Tracking
         │
         ├─► Inventory Module
         │   ├─ Product Master
         │   ├─ Stock Management
         │   ├─ Transfer Orders
         │   └─ Stock Reports
         │
         ├─► Sales Module
         │   ├─ Sales Orders
         │   ├─ Invoices
         │   ├─ Collections
         │   └─ Sales Reports
         │
         ├─► Customer Module
         │   ├─ Customer Master
         │   ├─ Customer History
         │   └─ Credit Management
         │
         ├─► Accounting Module
         │   ├─ Ledger Setup
         │   ├─ Voucher Entry
         │   ├─ Bank Reconciliation
         │   └─ Financial Reports
         │
         └─► User Management
             ├─ User Profiles
             ├─ Role Assignment
             └─ Permission Matrix
```

## Data Flow Architecture

```
┌─────────────────────────────────┐
│        Client Event             │
│    (User Action in UI)          │
└────────────┬────────────────────┘
             │
             ▼
┌─────────────────────────────────┐
│    Angular Component/Service    │
│   • State Management (NgRx)     │
│   • Validation                  │
│   • Local Caching               │
└────────────┬────────────────────┘
             │
             ▼
┌─────────────────────────────────┐
│   HTTP Client Service           │
│   • JWT Token Injection         │
│   • Error Interception          │
│   • Retry Logic                 │
└────────────┬────────────────────┘
             │
             ▼
┌─────────────────────────────────┐
│   API Gateway (Request Level)   │
│   • CORS Validation             │
│   • Rate Limiting               │
│   • Request Logging             │
└────────────┬────────────────────┘
             │
             ▼
┌─────────────────────────────────┐
│   Authorization Middleware      │
│   • Token Validation            │
│   • Role-based Filtering        │
│   • Data Scoping (Org Hierarchy)│
└────────────┬────────────────────┘
             │
             ▼
┌─────────────────────────────────┐
│   Application Service Layer     │
│   • Business Logic              │
│   • Cross-module Operations     │
│   • Calculations & Rules        │
└────────────┬────────────────────┘
             │
             ▼
┌─────────────────────────────────┐
│   Repository Layer              │
│   • Query Optimization          │
│   • Bulk Operations             │
│   • Transaction Management      │
└────────────┬────────────────────┘
             │
             ▼
┌─────────────────────────────────┐
│   MSSQL Database                │
│   • Normalized Schema           │
│   • Indexed Queries             │
│   • ACID Compliance             │
└─────────────────────────────────┘
             │
             └─► Response flows back through all layers
                 with error handling at each step
```

## Security Architecture

```
┌────────────────────────────────────────────────────┐
│           AUTHENTICATION LAYER                     │
│  (JWT Tokens, Refresh Tokens, Session Mgmt)       │
└────────────────────┬───────────────────────────────┘
                     │
                     ▼
┌────────────────────────────────────────────────────┐
│        AUTHORIZATION LAYER (RBAC)                 │
│  ┌───────────────────────────────────────────┐   │
│  │ Role Assignment                           │   │
│  │ ├─ Administrator                          │   │
│  │ ├─ Manager (Zone/Region/Depot)           │   │
│  │ ├─ Sales User (POS)                       │   │
│  │ ├─ Inventory Clerk                        │   │
│  │ ├─ HR Officer                             │   │
│  │ ├─ Accountant                             │   │
│  │ └─ [Custom Roles]                         │   │
│  └───────────────────────────────────────────┘   │
└────────────────────┬───────────────────────────────┘
                     │
                     ▼
┌────────────────────────────────────────────────────┐
│        ROUTE GUARDS (Angular)                     │
│  • RoleGuard - Validates user role                │
│  • PermissionGuard - Validates specific actions   │
│  • DataScopeGuard - Filters by org hierarchy      │
└────────────────────────────────────────────────────┘
                     │
                     ▼
┌────────────────────────────────────────────────────┐
│     DATA-LEVEL SECURITY (Backend)                 │
│  • Query-level filtering by role                  │
│  • Organizational hierarchy enforcement           │
│  • Row-level security for multi-tenant data       │
│  • Audit logging of access                        │
└────────────────────────────────────────────────────┘
```

## Real-Time Features Architecture

```
┌─────────────────────────────────────────┐
│      WebSocket/SignalR Connection       │
│  (Bidirectional Real-time Channel)      │
└────────────┬────────────────────────────┘
             │
      ┌──────┴──────┐
      │             │
      ▼             ▼
┌──────────┐   ┌──────────────┐
│ CLIENT   │   │ SERVER       │
│Listeners │   │Broadcasters  │
└──────────┘   └──────────────┘
      │             │
      │◄────────────┤ Low Stock Alert
      │◄────────────┤ Sales Order Update
      │◄────────────┤ Payment Reminder
      │◄────────────┤ Dashboard Refresh
      │◄────────────┤ Leave Approval
      │             │
      └─────┬───────┘
            │
    (Role-based subscriptions)
    Each user receives notifications
    relevant to their role
```

## Scalability Considerations

1. **Frontend**: Lazy-loaded modules, code splitting per feature
2. **Backend**: Microservice-ready architecture, async operations
3. **Database**: Indexed columns, partitioned large tables, query optimization
4. **Caching**: Redis for session management and frequently accessed data
5. **Load Balancing**: Stateless API design supporting horizontal scaling
6. **Monitoring**: Application insights for performance tracking

## Performance Targets

- **API Response Time**: < 200ms (p95)
- **POS Product Search**: < 100ms
- **Dashboard Load**: < 500ms
- **Report Generation**: Incremental loading with pagination
- **Real-time Notifications**: < 1s delivery (WebSocket)

