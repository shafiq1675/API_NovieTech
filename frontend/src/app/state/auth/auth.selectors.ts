import { createFeatureSelector, createSelector } from '@ngrx/store';
import { AuthState } from './auth.reducer';

export const selectAuthState = createFeatureSelector<AuthState>('auth');

export const selectIsAuthenticated = createSelector(
  selectAuthState,
  (state: AuthState) => state.isAuthenticated
);

export const selectCurrentUser = createSelector(
  selectAuthState,
  (state: AuthState) => state.user
);

export const selectToken = createSelector(
  selectAuthState,
  (state: AuthState) => state.token
);

export const selectUserRoles = createSelector(
  selectAuthState,
  (state: AuthState) => state.roles
);

export const selectUserPermissions = createSelector(
  selectAuthState,
  (state: AuthState) => state.permissions
);

export const selectAuthLoading = createSelector(
  selectAuthState,
  (state: AuthState) => state.loading
);

export const selectAuthError = createSelector(
  selectAuthState,
  (state: AuthState) => state.error
);

export const selectUserBranchId = createSelector(
  selectCurrentUser,
  (user) => user?.branchId || null
);

export const selectHasPermission = (permission: string) =>
  createSelector(
    selectUserPermissions,
    (permissions) => permissions.some(p => p.name === permission)
  );

export const selectHasRole = (role: string) =>
  createSelector(
    selectUserRoles,
    (roles) => roles.some(r => r.name === role)
  );
