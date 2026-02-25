import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-pending-orders',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="max-w-7xl mx-auto px-6 py-8">
      <h1 class="text-3xl font-bold mb-6">Pending Orders</h1>
      <p class="text-slate-600 dark:text-slate-400">Pending orders management coming soon...</p>
    </div>
  `
})
export class PendingOrdersComponent {}
