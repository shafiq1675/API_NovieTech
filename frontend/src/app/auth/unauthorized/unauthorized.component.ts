import { Component, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-unauthorized',
  standalone: true,
  imports: [CommonModule, RouterLink],
  template: `
    <div class="unauthorized-container">
      <div class="error-content">
        <h1>403</h1>
        <h2>Access Denied</h2>
        <p>You do not have permission to access this resource.</p>
        <a routerLink="/dashboard" class="btn-back">Go to Dashboard</a>
      </div>
    </div>
  `,
  styleUrls: ['./unauthorized.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class UnauthorizedComponent {}
