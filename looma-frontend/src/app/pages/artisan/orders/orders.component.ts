import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-artisan-orders',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="min-h-screen bg-background-light dark:bg-background-dark">
      <div class="max-w-7xl mx-auto px-6 py-8">
        <div class="mb-8">
          <h1 class="text-3xl font-bold mb-2">Orders</h1>
          <p class="text-slate-600 dark:text-slate-400">Manage your customer orders</p>
        </div>

        <div class="bg-white dark:bg-slate-800 rounded-xl shadow-sm border border-slate-200 dark:border-slate-700 p-12 text-center">
          <span class="material-symbols-outlined text-slate-300 dark:text-slate-600 text-6xl mb-4">shopping_cart</span>
          <h2 class="text-xl font-bold mb-2">No orders yet</h2>
          <p class="text-slate-500 dark:text-slate-400">Orders from customers will appear here</p>
        </div>
      </div>
    </div>
  `
})
export class ArtisanOrdersComponent {}
