import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterOutlet } from '@angular/router';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, RouterOutlet],
  template: `<router-outlet></router-outlet> <footer class="app-footer">
  NovieTech — Smart. Simple. Powerful ERP & POS Solutions.
</footer>`,
  styleUrls: ['./app.component.scss']
})
export class AppComponent {
  title = 'NovieTech - Enterprise Point of Sale and ERP System';
}
