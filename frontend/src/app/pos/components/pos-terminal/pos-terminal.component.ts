import { Component, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-pos-terminal',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="pos-terminal">
      <h1>POS Terminal</h1>
      <p>POS Terminal component is under development...</p>
    </div>
  `,
  styleUrls: ['./pos-terminal.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class POSTerminalComponent {}
