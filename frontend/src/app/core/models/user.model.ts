/**
 * User and Role Models
 */
export interface Role {
  id: number;
  name: string;
  description: string;
  isActive: boolean;
  isSystem: boolean;
}

export interface Permission {
  id: number;
  name: string;
  description: string;
  module: string;
  action: string;
}

export interface RolePermissionMatrix {
  roleId: number;
  permissionIds: number[];
}

export interface UserRole {
  userId: number;
  roleId: number;
  role: Role;
  effectiveFrom: Date;
  effectiveTo?: Date;
}
