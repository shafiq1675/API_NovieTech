/**
 * Authentication Models
 */
import { Role, Permission } from './user.model';

export interface User {
  id: number;
  username: string;
  email: string;
  firstName: string;
  lastName: string;
  branchId: number;
  depotId?: number;
  regionId?: number;
  zoneId?: number;
  isActive: boolean;
  lastLogin?: Date;
}

export interface AuthResponse {
  token: string;
  user: User;
  permissions: Permission[];
  roles: Role[];
}

export interface LoginRequest {
  username: string;
  password: string;
}

export interface RefreshTokenRequest {
  token: string;
  refreshToken: string;
}
