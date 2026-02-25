import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-artisan-analytics',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="min-h-screen bg-background-light dark:bg-background-dark">
      <div class="max-w-7xl mx-auto px-6 py-8">
        <div class="mb-8">
          <h1 class="text-3xl font-bold mb-2">Analytics</h1>
          <p class="text-slate-600 dark:text-slate-400">Track your shop performance</p>
        </div>

        <div class="grid grid-cols-1 md:grid-cols-3 gap-6 mb-8">
          <div class="bg-white dark:bg-slate-800 p-6 rounded-xl shadow-sm border border-slate-200 dark:border-slate-700">
            <h3 class="text-sm font-semibold text-slate-600 dark:text-slate-400 mb-2">Total Views</h3>
            <p class="text-3xl font-bold">0</p>
          </div>
          <div class="bg-white dark:bg-slate-800 p-6 rounded-xl shadow-sm border border-slate-200 dark:border-slate-700">
            <h3 class="text-sm font-semibold text-slate-600 dark:text-slate-400 mb-2">Conversion Rate</h3>
            <p class="text-3xl font-bold">0%</p>
          </div>
          <div class="bg-white dark:bg-slate-800 p-6 rounded-xl shadow-sm border border-slate-200 dark:border-slate-700">
            <h3 class="text-sm font-semibold text-slate-600 dark:text-slate-400 mb-2">Avg. Order Value</h3>
            <p class="text-3xl font-bold">$0</p>
          </div>
        </div>

        <div class="bg-white dark:bg-slate-800 rounded-xl shadow-sm border border-slate-200 dark:border-slate-700 p-8 text-center">
          <span class="material-symbols-outlined text-slate-300 dark:text-slate-600 text-6xl mb-4">analytics</span>
          <h2 class="text-xl font-bold mb-2">No data yet</h2>
          <p class="text-slate-500 dark:text-slate-400">Analytics will appear once you have products and orders</p>
        </div>
      </div>
    </div>
  `
})
export class ArtisanAnalyticsComponent {}
