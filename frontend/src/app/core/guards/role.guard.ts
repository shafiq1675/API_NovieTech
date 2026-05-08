import { Injectable } from '@angular/core';
import { Router, ActivatedRouteSnapshot } from '@angular/router';
import { AuthService } from '../services/auth.service';
import { NotificationService } from '../services/notification.service';

@Injectable({ providedIn: 'root' })
export class RoleGuard {
  constructor(
    private auth: AuthService,
    private router: Router,
    private notification: NotificationService
  ) {}

  canActivate(route: ActivatedRouteSnapshot): boolean {
    const requiredRoles = route.data['roles'] as string[];
    const user = this.auth.getCurrentUser();

    if (!user) {
      this.notification.error('User not found');
      this.router.navigate(['/login']);
      return false;
    }

    if (!requiredRoles || requiredRoles.length === 0) {
      return true;
    }

    // Note: This would need to be implemented with actual role checking from the backend
    // For now, we assume the user has the required roles if authenticated
    this.notification.error('You do not have permission to access this resource');
    this.router.navigate(['/unauthorized']);
    return false;
  }
}
