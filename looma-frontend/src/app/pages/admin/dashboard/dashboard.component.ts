import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="max-w-7xl mx-auto px-6 py-8">
      <h1 class="text-3xl font-bold mb-6">Admin Dashboard</h1>
      <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
        <div class="bg-white dark:bg-slate-800 p-6 rounded-lg shadow">
          <h3 class="text-lg font-semibold mb-2">Total Users</h3>
          <p class="text-3xl font-bold text-primary">1,234</p>
        </div>
        <div class="bg-white dark:bg-slate-800 p-6 rounded-lg shadow">
          <h3 class="text-lg font-semibold mb-2">Total Orders</h3>
          <p class="text-3xl font-bold text-primary">567</p>
        </div>
        <div class="bg-white dark:bg-slate-800 p-6 rounded-lg shadow">
          <h3 class="text-lg font-semibold mb-2">Revenue</h3>
          <p class="text-3xl font-bold text-primary">$45,678</p>
        </div>
      </div>
    </div>
  `
})
export class DashboardComponent {}
