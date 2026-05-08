import { createReducer, on } from '@ngrx/store';
import { User } from '../../core/models/auth.model';
import { Role, Permission } from '../../core/models/user.model';
import * as AuthActions from './auth.actions';

export interface AuthState {
  isAuthenticated: boolean;
  user: User | null;
  token: string | null;
  roles: Role[];
  permissions: Permission[];
  loading: boolean;
  error: string | null;
}

export const initialAuthState: AuthState = {
  isAuthenticated: false,
  user: null,
  token: null,
  roles: [],
  permissions: [],
  loading: false,
  error: null
};

export const authReducer = createReducer(
  initialAuthState,

  // Login
  on(AuthActions.login, (state) => ({
    ...state,
    loading: true,
    error: null
  })),

  on(AuthActions.loginSuccess, (state, { response }) => ({
    ...state,
    isAuthenticated: true,
    user: response.user,
    token: response.token,
    roles: response.roles,
    permissions: response.permissions,
    loading: false,
    error: null
  })),

  on(AuthActions.loginFailure, (state, { error }) => ({
    ...state,
    isAuthenticated: false,
    loading: false,
    error
  })),

  // Logout
  on(AuthActions.logout, (state) => ({
    ...state,
    isAuthenticated: false,
    user: null,
    token: null,
    roles: [],
    permissions: [],
    error: null
  })),

  // Load Current User
  on(AuthActions.loadCurrentUser, (state) => ({
    ...state,
    loading: true
  })),

  on(AuthActions.loadCurrentUserSuccess, (state, { user }) => ({
    ...state,
    user,
    loading: false
  })),

  on(AuthActions.loadCurrentUserFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  })),

  // Load Permissions
  on(AuthActions.loadPermissions, (state) => ({
    ...state,
    loading: true
  })),

  on(AuthActions.loadPermissionsSuccess, (state, { permissions }) => ({
    ...state,
    permissions,
    loading: false
  })),

  on(AuthActions.loadPermissionsFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  })),

  // Update User Role
  on(AuthActions.updateUserRole, (state, { roles }) => ({
    ...state,
    roles
  }))
);
