import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import { NotificationMessage } from '../models/common.model';

@Injectable({ providedIn: 'root' })
export class NotificationService {
  private notificationsSubject = new BehaviorSubject<NotificationMessage[]>([]);
  public notifications$ = this.notificationsSubject.asObservable();

  /**
   * Show success notification
   */
  success(message: string, title: string = 'Success', duration: number = 3000): void {
    this.show({
      title,
      message,
      type: 'success',
      duration,
      dismissible: true
    });
  }

  /**
   * Show error notification
   */
  error(message: string, title: string = 'Error', duration?: number): void {
    this.show({
      title,
      message,
      type: 'error',
      duration,
      dismissible: true
    });
  }

  /**
   * Show warning notification
   */
  warning(message: string, title: string = 'Warning', duration: number = 4000): void {
    this.show({
      title,
      message,
      type: 'warning',
      duration,
      dismissible: true
    });
  }

  /**
   * Show info notification
   */
  info(message: string, title: string = 'Information', duration: number = 3000): void {
    this.show({
      title,
      message,
      type: 'info',
      duration,
      dismissible: true
    });
  }

  /**
   * Show custom notification
   */
  show(notification: NotificationMessage): void {
    const id = this.generateId();
    const notif = { ...notification, id };
    
    const currentNotifications = this.notificationsSubject.value;
    this.notificationsSubject.next([...currentNotifications, notif]);

    if (notification.duration) {
      setTimeout(() => this.dismiss(id), notification.duration);
    }
  }

  /**
   * Dismiss notification by ID
   */
  dismiss(id: string): void {
    const currentNotifications = this.notificationsSubject.value;
    this.notificationsSubject.next(currentNotifications.filter(n => n.id !== id));
  }

  /**
   * Clear all notifications
   */
  clearAll(): void {
    this.notificationsSubject.next([]);
  }

  /**
   * Generate unique ID
   */
  private generateId(): string {
    return `notification-${Date.now()}-${Math.random().toString(36).substr(2, 9)}`;
  }
}
