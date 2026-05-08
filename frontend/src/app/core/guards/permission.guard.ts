import { Injectable } from '@angular/core';
import { Router, ActivatedRouteSnapshot, RouterStateSnapshot } from '@angular/router';
import { AuthService } from '../services/auth.service';
import { NotificationService } from '../services/notification.service';

@Injectable({ providedIn: 'root' })
export class PermissionGuard {
  constructor(
    private auth: AuthService,
    private router: Router,
    private notification: NotificationService
  ) {}

  canActivate(route: ActivatedRouteSnapshot, state: RouterStateSnapshot): boolean {
    const requiredPermissions = route.data['permissions'] as string[];
    
    if (!requiredPermissions || requiredPermissions.length === 0) {
      return true;
    }

    // Note: This would need to be implemented with actual permission checking
    // For now, we assume user has permissions if authenticated
    const user = this.auth.getCurrentUser();
    
    if (!user) {
      this.notification.error('User not found');
      this.router.navigate(['/login']);
      return false;
    }

    this.notification.error('You do not have the required permissions');
    this.router.navigate(['/unauthorized']);
    return false;
  }
}
