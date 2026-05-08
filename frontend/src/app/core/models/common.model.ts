/**
 * Common Models and DTOs
 */
export interface ApiResponse<T> {
  success: boolean;
  data?: T;
  message?: string;
  errors?: ValidationError[];
  statusCode: number;
  timestamp: Date;
}

export interface PaginatedResponse<T> {
  items: T[];
  totalRecords: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
}

export interface ValidationError {
  field: string;
  message: string;
}

export interface Filter {
  field: string;
  operator: string; // 'eq', 'contains', 'gt', 'lt', 'between', etc.
  value: any;
}

export interface SortState {
  column: string | null;
  direction: 'asc' | 'desc';
}

export interface PageRequest {
  pageNumber: number;
  pageSize: number;
  sortBy?: string;
  sortDirection?: 'asc' | 'desc';
  filters?: Filter[];
}

export interface NotificationMessage {
  id?: string;
  title: string;
  message: string;
  type: 'success' | 'error' | 'warning' | 'info';
  duration?: number;
  dismissible?: boolean;
}
