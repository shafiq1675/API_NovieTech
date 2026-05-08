# NovieTech Angular Frontend

Enterprise-grade Angular 18+ frontend application for the NovieTech POS/ERP System.

## Project Structure

```
src/
├── app/
│   ├── core/              # Core services, guards, interceptors
│   ├── pos/               # POS Terminal module
│   ├── erp/               # ERP Backend modules (HRM, Inventory, Sales, etc.)
│   ├── shared/            # Shared components, pipes, directives
│   ├── state/             # NgRx state management
│   ├── dashboard/         # Dashboard component
│   ├── auth/              # Authentication components
│   └── app-routing.ts     # Main routing configuration
├── assets/                # Static assets (images, icons)
├── environments/          # Environment configurations
└── styles.scss            # Global styles and theme variables
```

## Installation

1. Install dependencies:
```bash
cd frontend
npm install
```

2. Configure environment:
- Edit `src/environments/environment.ts` for development
- Edit `src/environments/environment.prod.ts` for production

## Development

Start the development server:
```bash
npm start
```

Navigate to `http://localhost:4200/`

## Build

Build for production:
```bash
npm run build:prod
```

## Key Technologies

- **Angular 18+**: Enterprise framework with standalone components
- **NgRx**: Centralized state management
- **TypeScript 5.2**: Strict type safety
- **SCSS**: Styling with theme variables
- **Reactive Forms**: Dynamic form handling

## Architecture Highlights

### State Management
- Centralized auth state
- Selectors for derived state
- Effects for side effects
- Time-travel debugging support

### Guards & Interceptors
- Route protection (Auth, Role, Permission guards)
- JWT token injection (Auth interceptor)
- Error handling (Error interceptor)
- Request/response logging (Logging interceptor)

### Styling
- White + Vivid Green (#00D084) color scheme
- CSS Grid and Flexbox for responsive layouts
- SCSS variables for consistent theming
- Accessible form controls and buttons

## Module Overview

### POS Terminal
Single-page workspace optimized for fast sales operations:
- Product search and barcode scanning
- Shopping cart management
- Customer selector
- Payment processing
- Invoice printing

### ERP Modules
- **HRM**: Employee, leave, attendance, salary, KPI management
- **Inventory**: Product master, stock tracking, transfers
- **Sales**: Orders, invoicing, collections, reports
- **Customer**: Master data, credit, relationships
- **Accounting**: Vouchers, ledgers, reports
- **User Management**: Roles, permissions, user setup

## Performance Optimization

- OnPush change detection strategy
- Lazy loading of feature modules
- Code splitting via routing
- Unsubscribe patterns (takeUntil/async pipe)
- Memoized selectors

## Testing

Run unit tests:
```bash
npm test
```

Run end-to-end tests:
```bash
npm run e2e
```

## For More Details

See [Angular Architecture Documentation](../documentation/ANGULAR_ARCHITECTURE.md)
