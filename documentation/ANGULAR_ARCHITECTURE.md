# Angular Architecture & Component Structure

## Project Setup

### Angular Version & Dependencies
```json
{
  "dependencies": {
    "@angular/core": "^18.0.0",
    "@angular/common": "^18.0.0",
    "@angular/platform-browser": "^18.0.0",
    "@angular/router": "^18.0.0",
    "@angular/forms": "^18.0.0",
    "@ngrx/store": "^18.0.0",
    "@ngrx/effects": "^18.0.0",
    "@ngrx/router-store": "^18.0.0",
    "rxjs": "^7.8.0",
    "typescript": "^5.2.0"
  },
  "devDependencies": {
    "@angular/cli": "^18.0.0",
    "@angular/compiler-cli": "^18.0.0",
    "jasmine-core": "^5.0.0",
    "karma": "^6.4.0"
  }
}
```

---

## Project Structure

```
src/
├── app/
│   ├── core/
│   │   ├── guards/
│   │   │   ├── auth.guard.ts
│   │   │   ├── role.guard.ts
│   │   │   └── permission.guard.ts
│   │   ├── services/
│   │   │   ├── auth.service.ts
│   │   │   ├── api.service.ts
│   │   │   ├── date-helper.service.ts
│   │   │   ├── notification.service.ts
│   │   │   └── storage.service.ts
│   │   ├── interceptors/
│   │   │   ├── auth.interceptor.ts
│   │   │   ├── error.interceptor.ts
│   │   │   └── logging.interceptor.ts
│   │   └── models/
│   │       ├── user.model.ts
│   │       ├── auth.model.ts
│   │       └── common.model.ts
│   │
│   ├── pos/
│   │   ├── pos.module.ts
│   │   ├── pos.routing.ts
│   │   ├── components/
│   │   │   ├── pos-terminal/
│   │   │   │   ├── pos-terminal.component.ts
│   │   │   │   ├── pos-terminal.component.html
│   │   │   │   ├── pos-terminal.component.scss
│   │   │   │   └── pos-terminal.component.spec.ts
│   │   │   ├── product-search/
│   │   │   ├── cart-panel/
│   │   │   ├── customer-selector/
│   │   │   ├── payment-processor/
│   │   │   ├── invoice-printer/
│   │   │   └── pos-dashboard/
│   │   ├── services/
│   │   │   ├── pos-sales.service.ts
│   │   │   ├── cart.service.ts
│   │   │   ├── pos-inventory.service.ts
│   │   │   └── pos-payment.service.ts
│   │   └── state/
│   │       ├── pos.actions.ts
│   │       ├── pos.reducer.ts
│   │       ├── pos.effects.ts
│   │       └── pos.selectors.ts
│   │
│   ├── erp/
│   │   ├── erp.module.ts
│   │   ├── erp.routing.ts
│   │   ├── layout/
│   │   │   ├── erp-layout/
│   │   │   ├── sidebar/
│   │   │   └── topbar/
│   │   │
│   │   ├── modules/
│   │   │   ├── hrm/
│   │   │   │   ├── hrm.module.ts
│   │   │   │   ├── hrm.routing.ts
│   │   │   │   ├── components/
│   │   │   │   │   ├── employee-list/
│   │   │   │   │   ├── employee-detail/
│   │   │   │   │   ├── employee-form/
│   │   │   │   │   ├── leave-management/
│   │   │   │   │   ├── attendance-tracker/
│   │   │   │   │   ├── salary-management/
│   │   │   │   │   ├── loan-tracker/
│   │   │   │   │   └── kpi-dashboard/
│   │   │   │   ├── services/
│   │   │   │   │   ├── employee.service.ts
│   │   │   │   │   ├── leave.service.ts
│   │   │   │   │   ├── attendance.service.ts
│   │   │   │   │   ├── salary.service.ts
│   │   │   │   │   └── kpi.service.ts
│   │   │   │   └── state/
│   │   │   │
│   │   │   ├── inventory/
│   │   │   │   ├── inventory.module.ts
│   │   │   │   ├── components/
│   │   │   │   │   ├── product-master/
│   │   │   │   │   ├── stock-management/
│   │   │   │   │   ├── category-management/
│   │   │   │   │   ├── brand-management/
│   │   │   │   │   ├── stock-reports/
│   │   │   │   │   └── transfer-orders/
│   │   │   │   ├── services/
│   │   │   │   │   ├── product.service.ts
│   │   │   │   │   ├── stock.service.ts
│   │   │   │   │   └── inventory-report.service.ts
│   │   │   │   └── state/
│   │   │   │
│   │   │   ├── sales/
│   │   │   │   ├── sales.module.ts
│   │   │   │   ├── components/
│   │   │   │   │   ├── sales-order-list/
│   │   │   │   │   ├── sales-order-form/
│   │   │   │   │   ├── invoice-management/
│   │   │   │   │   ├── collection-management/
│   │   │   │   │   └── sales-reports/
│   │   │   │   ├── services/
│   │   │   │   │   ├── sales-order.service.ts
│   │   │   │   │   ├── invoice.service.ts
│   │   │   │   │   ├── payment.service.ts
│   │   │   │   │   └── sales-report.service.ts
│   │   │   │   └── state/
│   │   │   │
│   │   │   ├── customer/
│   │   │   │   ├── customer.module.ts
│   │   │   │   ├── components/
│   │   │   │   │   ├── customer-list/
│   │   │   │   │   ├── customer-form/
│   │   │   │   │   └── customer-detail/
│   │   │   │   ├── services/
│   │   │   │   │   └── customer.service.ts
│   │   │   │   └── state/
│   │   │   │
│   │   │   ├── accounting/
│   │   │   │   ├── accounting.module.ts
│   │   │   │   ├── components/
│   │   │   │   │   ├── voucher-entry/
│   │   │   │   │   ├── ledger-setup/
│   │   │   │   │   ├── ledger-inquiry/
│   │   │   │   │   └── financial-reports/
│   │   │   │   ├── services/
│   │   │   │   │   ├── voucher.service.ts
│   │   │   │   │   ├── ledger.service.ts
│   │   │   │   │   └── accounting-report.service.ts
│   │   │   │   └── state/
│   │   │   │
│   │   │   └── user-management/
│   │   │       ├── user-management.module.ts
│   │   │       ├── components/
│   │   │   ├── user-list/
│   │   │   ├── user-form/
│   │   │   ├── role-management/
│   │   │   └── permission-matrix/
│   │   │       ├── services/
│   │   │       │   ├── user.service.ts
│   │   │       │   └── role.service.ts
│   │   │       └── state/
│   │   │
│   │   └── dashboard/
│   │       ├── components/
│   │       │   ├── erp-dashboard/
│   │       │   ├── sales-widget/
│   │       │   ├── inventory-widget/
│   │       │   ├── hr-widget/
│   │       │   └── accounting-widget/
│   │       └── services/
│   │           └── dashboard.service.ts
│   │
│   ├── shared/
│   │   ├── components/
│   │   │   ├── grid/
│   │   │   │   ├── data-grid.component.ts
│   │   │   │   ├── data-grid.component.html
│   │   │   │   ├── data-grid.component.scss
│   │   │   │   └── grid-column.ts
│   │   │   ├── modal/
│   │   │   │   ├── modal.component.ts
│   │   │   │   ├── modal.service.ts
│   │   │   │   ├── modal.component.html
│   │   │   │   └── modal.component.scss
│   │   │   ├── notification/
│   │   │   │   ├── toast.component.ts
│   │   │   │   ├── toast.component.html
│   │   │   │   └── toast.component.scss
│   │   │   ├── breadcrumb/
│   │   │   ├── pagination/
│   │   │   ├── filter-panel/
│   │   │   ├── buttons/
│   │   │   ├── forms/
│   │   │   │   ├── text-input/
│   │   │   │   ├── dropdown-select/
│   │   │   │   ├── date-picker/
│   │   │   │   ├── checkbox/
│   │   │   │   └── radio-button/
│   │   │   └── loading-spinner/
│   │   │
│   │   ├── directives/
│   │   │   ├── highlight.directive.ts
│   │   │   ├── auto-focus.directive.ts
│   │   │   ├── number-format.directive.ts
│   │   │   └── debounce.directive.ts
│   │   │
│   │   ├── pipes/
│   │   │   ├── currency.pipe.ts
│   │   │   ├── date-format.pipe.ts
│   │   │   ├── number-format.pipe.ts
│   │   │   ├── truncate.pipe.ts
│   │   │   ├── safe-html.pipe.ts
│   │   │   └── translate.pipe.ts
│   │   │
│   │   └── shared.module.ts
│   │
│   ├── state/
│   │   ├── app.actions.ts
│   │   ├── app.reducer.ts
│   │   ├── app.state.ts
│   │   ├── auth/
│   │   │   ├── auth.actions.ts
│   │   │   ├── auth.reducer.ts
│   │   │   ├── auth.effects.ts
│   │   │   └── auth.selectors.ts
│   │   └── notification/
│   │       ├── notification.actions.ts
│   │       ├── notification.reducer.ts
│   │       └── notification.selectors.ts
│   │
│   ├── app.component.ts
│   ├── app.component.html
│   ├── app.component.scss
│   ├── app.routing.ts
│   ├── app.config.ts
│   └── app.module.ts
│
├── assets/
│   ├── styles/
│   │   ├── variables.scss
│   │   ├── themes.scss
│   │   ├── branding.scss
│   │   ├── grid.scss
│   │   ├── forms.scss
│   │   ├── utilities.scss
│   │   └── global.scss
│   ├── images/
│   └── icons/
│
├── environments/
│   ├── environment.ts
│   ├── environment.prod.ts
│   └── environment.staging.ts
│
├── main.ts
├── index.html
└── styles.scss

```

---

## Core Architecture Patterns

### 1. State Management with NgRx

#### Auth State (Core)
```typescript
// state/auth/auth.state.ts
export interface AuthState {
  isAuthenticated: boolean;
  user: User | null;
  token: string | null;
  roles: Role[];
  permissions: Permission[];
  loading: boolean;
  error: string | null;
}

// state/auth/auth.selectors.ts
export const selectIsAuthenticated = (state: AppState) => state.auth.isAuthenticated;
export const selectCurrentUser = (state: AppState) => state.auth.user;
export const selectUserRoles = (state: AppState) => state.auth.roles;
export const selectUserPermissions = (state: AppState) => state.auth.permissions;

// state/auth/auth.actions.ts
export const login = createAction('[Auth] Login', props<{ username: string; password: string }>());
export const loginSuccess = createAction('[Auth] Login Success', props<{ token: string; user: User }>());
export const logout = createAction('[Auth] Logout');
export const loadPermissions = createAction('[Auth] Load Permissions');
```

#### POS Module State
```typescript
// pos/state/pos.state.ts
export interface POSState {
  cart: CartItem[];
  selectedCustomer: Customer | null;
  totalAmount: number;
  paymentInfo: PaymentInfo | null;
  currentOrder: SalesOrder | null;
  loading: boolean;
  error: string | null;
}

// pos/state/pos.actions.ts
export const addToCart = createAction('[POS] Add To Cart', props<{ product: Product; quantity: number }>());
export const removeFromCart = createAction('[POS] Remove From Cart', props<{ productId: number }>());
export const selectCustomer = createAction('[POS] Select Customer', props<{ customer: Customer }>());
export const processPayment = createAction('[POS] Process Payment', props<{ paymentInfo: PaymentInfo }>());
export const completeSale = createAction('[POS] Complete Sale');
```

#### Inventory Module State
```typescript
// erp/modules/inventory/state/inventory.state.ts
export interface InventoryState {
  products: Product[];
  stock: StockInfo[];
  categories: Category[];
  brands: Brand[];
  selectedProduct: Product | null;
  filters: StockFilters;
  loading: boolean;
  totalRecords: number;
  pageNumber: number;
  pageSize: number;
}
```

---

## Service Layer Architecture

### API Service (Core)
```typescript
// core/services/api.service.ts
@Injectable({ providedIn: 'root' })
export class ApiService {
  private readonly API_URL = environment.apiUrl;

  constructor(private http: HttpClient, private auth: AuthService) {}

  get<T>(endpoint: string, params?: any): Observable<T> {
    return this.http.get<T>(`${this.API_URL}${endpoint}`, { params });
  }

  post<T>(endpoint: string, body: any): Observable<T> {
    return this.http.post<T>(`${this.API_URL}${endpoint}`, body);
  }

  put<T>(endpoint: string, body: any): Observable<T> {
    return this.http.put<T>(`${this.API_URL}${endpoint}`, body);
  }

  delete<T>(endpoint: string): Observable<T> {
    return this.http.delete<T>(`${this.API_URL}${endpoint}`);
  }
}
```

### Date Helper Service
```typescript
// core/services/date-helper.service.ts
@Injectable({ providedIn: 'root' })
export class DateHelperService {
  private timezone = 'Asia/Kolkata';

  constructor(private settings: SystemSettingsService) {
    this.loadTimezone();
  }

  toLocalDateTime(utcDate: Date): Date {
    // Convert UTC to local timezone
  }

  toUTCDateTime(localDate: Date): Date {
    // Convert local timezone to UTC
  }

  formatDate(date: Date, format: string): string {
    // Format with locale awareness
  }

  getFinancialYear(date: Date): string {
    // Get financial year (April to March)
  }

  getDaysDifference(startDate: Date, endDate: Date): number {
    // Calculate working days excluding weekends/holidays
  }
}
```

### Auth Interceptor
```typescript
// core/interceptors/auth.interceptor.ts
@Injectable()
export class AuthInterceptor implements HttpInterceptor {
  constructor(private auth: AuthService, private router: Router) {}

  intercept(req: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {
    const token = this.auth.getToken();
    
    if (token) {
      req = req.clone({
        setHeaders: {
          Authorization: `Bearer ${token}`
        }
      });
    }

    return next.handle(req).pipe(
      catchError((error) => {
        if (error.status === 401) {
          this.auth.logout();
          this.router.navigate(['/login']);
        }
        return throwError(() => error);
      })
    );
  }
}
```

---

## POS Terminal Component Architecture

### Single-Page Workspace Design

```typescript
// pos/components/pos-terminal/pos-terminal.component.ts
@Component({
  selector: 'app-pos-terminal',
  templateUrl: './pos-terminal.component.html',
  styleUrls: ['./pos-terminal.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class POSTerminalComponent implements OnInit {
  // Main Cart Panel (Left)
  @ViewChild('cartPanel') cartPanel: CartPanelComponent;
  
  // Product Search Area (Center)
  @ViewChild('productSearch') productSearch: ProductSearchComponent;
  
  // Dashboard Panel (Right)
  @ViewChild('dashboardPanel') dashboardPanel: POSDashboardComponent;
  
  // Payment Module (Bottom)
  @ViewChild('paymentProcessor') paymentProcessor: PaymentProcessorComponent;

  cart$ = this.store.select(selectCart);
  selectedCustomer$ = this.store.select(selectSelectedCustomer);
  totalAmount$ = this.store.select(selectTotalAmount);
  loading$ = this.store.select(selectPOSLoading);

  constructor(
    private store: Store<POSState>,
    private posService: POSSalesService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.initializePOSTerminal();
    this.subscribeToRealTimeUpdates();
  }

  /**
   * Add product to cart with optimistic update
   * Triggers immediate UI update while API call completes
   */
  addProductToCart(product: Product, quantity: number): void {
    this.store.dispatch(addToCart({ product, quantity }));
  }

  /**
   * Open customer selector modal without leaving main interface
   */
  openCustomerSelector(): void {
    // Modal shown as overlay, not navigation
  }

  /**
   * Process payment without navigation
   * Opens payment processor panel
   */
  processPayment(): void {
    this.paymentProcessor.open();
  }

  /**
   * Complete sale and print invoice
   * All in POS context
   */
  completeSale(paymentInfo: PaymentInfo): void {
    this.store.dispatch(processPayment({ paymentInfo }));
    // Auto-print invoice
    // Show receipt
    // Reset UI for next transaction
  }

  /**
   * Real-time stock monitoring
   */
  private subscribeToRealTimeUpdates(): void {
    this.posService.subscribeToStockUpdates().subscribe(
      (stockUpdate) => this.onStockUpdate(stockUpdate)
    );
  }
}
```

### Cart Panel Component
```typescript
// pos/components/cart-panel/cart-panel.component.ts
@Component({
  selector: 'app-cart-panel',
  templateUrl: './cart-panel.component.html',
  styleUrls: ['./cart-panel.component.scss']
})
export class CartPanelComponent {
  @Output() removeItem = new EventEmitter<number>();
  @Output() updateQuantity = new EventEmitter<{ productId: number; quantity: number }>();
  @Output() applyDiscount = new EventEmitter<{ productId: number; discount: number }>();

  cartItems$ = this.store.select(selectCartItems);
  totalAmount$ = this.store.select(selectTotalAmount);
  taxAmount$ = this.store.select(selectTaxAmount);

  constructor(private store: Store<POSState>) {}

  /**
   * Quick keyboard support for POS operations
   * F1: New Sale, F2: Discounts, F3: Void Item, F12: Complete Sale
   */
  @HostListener('keydown', ['$event'])
  handleKeyboardShortcuts(event: KeyboardEvent): void {
    // Handle POS shortcuts
  }
}
```

### Product Search Component
```typescript
// pos/components/product-search/product-search.component.ts
@Component({
  selector: 'app-product-search',
  templateUrl: './product-search.component.html',
  styleUrls: ['./product-search.component.scss']
})
export class ProductSearchComponent implements OnInit {
  @Output() productSelected = new EventEmitter<Product>();

  searchTerm$ = new BehaviorSubject<string>('');
  products$ = this.searchTerm$.pipe(
    debounceTime(300),
    switchMap(term => this.inventory.searchProducts(term)),
    startWith([])
  );

  /**
   * Barcode scanning support
   * Automatic product lookup on scan
   */
  @HostListener('window:keydown', ['$event'])
  handleBarcodeScan(event: KeyboardEvent): void {
    // Detect barcode scanner input
    // Automatically add to cart when complete barcode detected
  }

  searchProducts(term: string): void {
    this.searchTerm$.next(term);
  }

  selectProduct(product: Product): void {
    this.productSelected.emit(product);
  }
}
```

---

## ERP Backend Component Hierarchy

### Dashboard Navigation Model
```typescript
// erp/layout/sidebar/sidebar.component.ts
@Component({
  selector: 'app-erp-sidebar',
  templateUrl: './sidebar.component.html',
  styleUrls: ['./sidebar.component.scss']
})
export class SidebarComponent implements OnInit {
  modules$: Observable<ModuleMenus[]>;
  userPermissions$: Observable<Permission[]>;

  constructor(
    private user: UserService,
    private store: Store<AppState>
  ) {}

  ngOnInit(): void {
    // Load modules based on user role and branch
    this.modules$ = this.store.select(selectAccessibleModules);
  }

  /**
   * Menu structure:
   * 1. HRM
   *    - Employee Master
   *    - Leave Management
   *    - Attendance
   *    - Salary Management
   *    - Loan Tracking
   *    - KPI Management
   *
   * 2. Inventory
   *    - Product Master
   *    - Stock Management
   *    - Stock Reports
   *    - Transfer Orders
   *
   * 3. Sales
   *    - Sales Orders
   *    - Invoicing
   *    - Collections
   *    - Sales Reports
   *
   * 4. Customer
   *    - Customer Master
   *    - Customer Ledger
   *
   * 5. Accounting
   *    - Voucher Entry
   *    - Ledger Setup
   *    - Reports
   *
   * 6. User Management
   *    - User Setup
   *    - Role Assignment
   *    - Permission Matrix
   */
}
```

### HRM Module Master-Detail Pattern
```typescript
// erp/modules/hrm/components/employee-list/employee-list.component.ts
@Component({
  selector: 'app-employee-list',
  templateUrl: './employee-list.component.html'
})
export class EmployeeListComponent implements OnInit {
  employees$ = this.store.select(selectEmployees);
  selectedEmployee$ = this.store.select(selectSelectedEmployee);
  loading$ = this.store.select(selectLoading);

  gridColumns: GridColumnDef[] = [
    { field: 'employeeCode', header: 'Code', width: '10%' },
    { field: 'firstName', header: 'Name', width: '25%' },
    { field: 'departmentName', header: 'Department', width: '20%' },
    { field: 'designationName', header: 'Designation', width: '20%' },
    { field: 'status', header: 'Status', width: '15%' }
  ];

  actions: GridActionDef[] = [
    { label: 'View', icon: 'eye', callback: (row) => this.viewEmployee(row) },
    { label: 'Edit', icon: 'edit', callback: (row) => this.editEmployee(row) },
    { label: 'View Family', icon: 'people', callback: (row) => this.viewFamily(row) },
    { label: 'View Education', icon: 'book', callback: (row) => this.viewEducation(row) }
  ];

  constructor(
    private store: Store<HRMState>,
    private employee: EmployeeService
  ) {}

  ngOnInit(): void {
    this.store.dispatch(loadEmployees({
      branchId: this.getCurrentUserBranchId()
    }));
  }

  /**
   * Modal-based detail views
   * No page navigation within module
   */
  viewFamily(employee: Employee): void {
    this.modal.open(FamilyInformationComponent, { employee });
  }

  viewEducation(employee: Employee): void {
    this.modal.open(EducationHistoryComponent, { employee });
  }
}
```

---

## Data Grid Component (Reusable)

```typescript
// shared/components/grid/data-grid.component.ts
@Component({
  selector: 'app-data-grid',
  templateUrl: './data-grid.component.html',
  styleUrls: ['./data-grid.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class DataGridComponent<T> implements OnInit {
  @Input() data: T[] = [];
  @Input() columns: GridColumnDef[] = [];
  @Input() actions: GridActionDef[] = [];
  @Input() loading = false;
  @Input() pageSize = 50;
  @Input() totalRecords = 0;
  @Input() currentPage = 1;

  @Output() pageChange = new EventEmitter<number>();
  @Output() sortChange = new EventEmitter<SortEvent>();
  @Output() filterApplied = new EventEmitter<FilterEvent>();

  displayedColumns: string[] = [];
  sortState: SortState = { column: null, direction: 'asc' };

  ngOnInit(): void {
    this.displayedColumns = this.columns.map(c => c.field);
  }

  /**
   * Keyboard shortcuts for grid navigation
   * Arrow keys: Navigate cells
   * Enter: Edit/Select
   * Delete: Delete row
   */
  @HostListener('keydown', ['$event'])
  handleGridKeyboard(event: KeyboardEvent): void {
    // Grid keyboard navigation
  }

  onSort(column: GridColumnDef): void {
    if (this.sortState.column === column.field) {
      this.sortState.direction = this.sortState.direction === 'asc' ? 'desc' : 'asc';
    } else {
      this.sortState.column = column.field;
      this.sortState.direction = 'asc';
    }
    this.sortChange.emit(this.sortState);
  }

  onRowClick(row: T): void {
    // Handle row selection
  }

  getDisplayValue(row: T, column: GridColumnDef): any {
    const value = (row as any)[column.field];
    return column.formatter ? column.formatter(value) : value;
  }
}
```

---

## Color Scheme & Theme Variables

```scss
// assets/styles/variables.scss

// Primary Colors
$color-white: #FFFFFF;
$color-black: #000000;

// Vivid Green Accents
$color-green-primary: #00D084;      // Vivid Green
$color-green-light: #E8F9F4;        // Light Green Background
$color-green-dark: #009B6A;         // Dark Green for depth
$color-green-hover: #00C870;        // Hover State

// Neutral Colors
$color-gray-50: #F9FAFB;
$color-gray-100: #F3F4F6;
$color-gray-200: #E5E7EB;
$color-gray-300: #D1D5DB;
$color-gray-400: #9CA3AF;
$color-gray-500: #6B7280;
$color-gray-600: #4B5563;
$color-gray-700: #374151;
$color-gray-800: #1F2937;
$color-gray-900: #111827;

// Semantic Colors
$color-success: #10B981;
$color-warning: #F59E0B;
$color-error: #EF4444;
$color-info: #3B82F6;

// POS Terminal Theme
$pos-background: $color-white;
$pos-accent: $color-green-primary;
$pos-text: $color-gray-900;
$pos-border: $color-gray-200;
$pos-hover-bg: $color-green-light;

// ERP Backend Theme
$erp-sidebar-bg: $color-gray-900;
$erp-sidebar-text: $color-white;
$erp-sidebar-hover: $color-green-primary;
$erp-header-bg: $color-white;
$erp-content-bg: $color-gray-50;

// Typography
$font-family-base: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
$font-size-base: 14px;
$font-size-sm: 12px;
$font-size-lg: 16px;
$font-size-xl: 18px;

// Spacing
$spacing-xs: 4px;
$spacing-sm: 8px;
$spacing-md: 12px;
$spacing-lg: 16px;
$spacing-xl: 24px;
$spacing-2xl: 32px;

// Borders & Shadows
$border-radius: 4px;
$border-radius-lg: 8px;
$box-shadow-sm: 0 1px 2px 0 rgba(0, 0, 0, 0.05);
$box-shadow-md: 0 4px 6px -1px rgba(0, 0, 0, 0.1);
$box-shadow-lg: 0 10px 15px -3px rgba(0, 0, 0, 0.1);
```

---

## Lazy Loading & Code Splitting Strategy

```typescript
// app.routing.ts
const routes: Routes = [
  {
    path: 'pos',
    loadChildren: () => import('./pos/pos.module').then(m => m.POSModule),
    canActivate: [AuthGuard, RoleGuard],
    data: { roles: ['SalesUser'] }
  },
  {
    path: 'erp',
    loadChildren: () => import('./erp/erp.module').then(m => m.ERPModule),
    canActivate: [AuthGuard, RoleGuard],
    data: { roles: ['Administrator', 'Manager', 'HROfficer', 'Accountant'] }
  }
];

// erp.routing.ts
const routes: Routes = [
  {
    path: 'hrm',
    loadChildren: () => import('./modules/hrm/hrm.module').then(m => m.HRMModule),
    canActivate: [PermissionGuard],
    data: { permissions: ['HRM.Read'] }
  },
  {
    path: 'inventory',
    loadChildren: () => import('./modules/inventory/inventory.module').then(m => m.InventoryModule),
    canActivate: [PermissionGuard],
    data: { permissions: ['Inventory.Read'] }
  }
];
```

---

## Performance Optimization

### Change Detection Strategy
```typescript
// Use OnPush for all components
@Component({
  changeDetection: ChangeDetectionStrategy.OnPush
})
```

### Unsubscribe Pattern
```typescript
// Use async pipe in templates to auto-unsubscribe
// Or use takeUntil pattern
private destroy$ = new Subject<void>();

ngOnInit(): void {
  this.service.data$
    .pipe(takeUntil(this.destroy$))
    .subscribe(data => this.process(data));
}

ngOnDestroy(): void {
  this.destroy$.next();
  this.destroy$.complete();
}
```

### Memoization with Selectors
```typescript
export const selectEmployeesByDepartment = createSelector(
  selectEmployees,
  selectSelectedDepartment,
  (employees, dept) => employees.filter(e => e.departmentId === dept.id)
);
```

