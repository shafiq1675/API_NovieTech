import { createAction, props } from '@ngrx/store';
import { User, LoginRequest, AuthResponse } from '../../core/models/auth.model';
import { Role, Permission } from '../../core/models/user.model';

export const login = createAction(
  '[Auth] Login',
  props<{ credentials: LoginRequest }>()
);

export const loginSuccess = createAction(
  '[Auth] Login Success',
  props<{ response: AuthResponse }>()
);

export const loginFailure = createAction(
  '[Auth] Login Failure',
  props<{ error: string }>()
);

export const logout = createAction(
  '[Auth] Logout'
);

export const loadCurrentUser = createAction(
  '[Auth] Load Current User'
);

export const loadCurrentUserSuccess = createAction(
  '[Auth] Load Current User Success',
  props<{ user: User }>()
);

export const loadCurrentUserFailure = createAction(
  '[Auth] Load Current User Failure',
  props<{ error: string }>()
);

export const loadPermissions = createAction(
  '[Auth] Load Permissions'
);

export const loadPermissionsSuccess = createAction(
  '[Auth] Load Permissions Success',
  props<{ permissions: Permission[] }>()
);

export const loadPermissionsFailure = createAction(
  '[Auth] Load Permissions Failure',
  props<{ error: string }>()
);

export const updateUserRole = createAction(
  '[Auth] Update User Role',
  props<{ roles: Role[] }>()
);
