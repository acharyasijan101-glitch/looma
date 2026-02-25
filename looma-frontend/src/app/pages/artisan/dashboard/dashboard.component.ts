import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../../services/auth.service';

@Component({
  selector: 'app-artisan-dashboard',
  standalone: true,
  imports: [CommonModule, RouterLink],
  template: `
    <div class="min-h-screen bg-background-light dark:bg-background-dark">
      <div class="max-w-7xl mx-auto px-6 py-8">
        <!-- Welcome Section -->
        <div class="mb-8">
          <h1 class="text-4xl font-bold mb-2">Welcome back, {{ userName }}!</h1>
          <p class="text-slate-600 dark:text-slate-400">Here's what's happening with your shop today.</p>
        </div>

        <!-- Stats Grid -->
        <div class="grid grid-cols-1 md:grid-cols-4 gap-6 mb-8">
          <div class="bg-white dark:bg-slate-800 p-6 rounded-xl shadow-sm border border-slate-200 dark:border-slate-700">
            <div class="flex items-center justify-between mb-4">
              <span class="material-symbols-outlined text-primary text-3xl">inventory_2</span>
              <span class="text-xs font-bold text-green-600 bg-green-100 dark:bg-green-900/30 px-2 py-1 rounded-full">Active</span>
            </div>
            <h3 class="text-sm font-semibold text-slate-600 dark:text-slate-400 mb-1">My Products</h3>
            <p class="text-3xl font-bold text-slate-900 dark:text-slate-100">0</p>
          </div>

          <div class="bg-white dark:bg-slate-800 p-6 rounded-xl shadow-sm border border-slate-200 dark:border-slate-700">
            <div class="flex items-center justify-between mb-4">
              <span class="material-symbols-outlined text-amber-500 text-3xl">pending</span>
              <span class="text-xs font-bold text-amber-600 bg-amber-100 dark:bg-amber-900/30 px-2 py-1 rounded-full">Pending</span>
            </div>
            <h3 class="text-sm font-semibold text-slate-600 dark:text-slate-400 mb-1">Pending Orders</h3>
            <p class="text-3xl font-bold text-slate-900 dark:text-slate-100">0</p>
          </div>

          <div class="bg-white dark:bg-slate-800 p-6 rounded-xl shadow-sm border border-slate-200 dark:border-slate-700">
            <div class="flex items-center justify-between mb-4">
              <span class="material-symbols-outlined text-blue-500 text-3xl">shopping_cart</span>
              <span class="text-xs font-bold text-blue-600 bg-blue-100 dark:bg-blue-900/30 px-2 py-1 rounded-full">This Month</span>
            </div>
            <h3 class="text-sm font-semibold text-slate-600 dark:text-slate-400 mb-1">Total Orders</h3>
            <p class="text-3xl font-bold text-slate-900 dark:text-slate-100">0</p>
          </div>

          <div class="bg-white dark:bg-slate-800 p-6 rounded-xl shadow-sm border border-slate-200 dark:border-slate-700">
            <div class="flex items-center justify-between mb-4">
              <span class="material-symbols-outlined text-green-500 text-3xl">payments</span>
              <span class="text-xs font-bold text-green-600 bg-green-100 dark:bg-green-900/30 px-2 py-1 rounded-full">Revenue</span>
            </div>
            <h3 class="text-sm font-semibold text-slate-600 dark:text-slate-400 mb-1">Total Earnings</h3>
            <p class="text-3xl font-bold text-slate-900 dark:text-slate-100">$0</p>
          </div>
        </div>

        <!-- Quick Actions -->
        <div class="grid grid-cols-1 md:grid-cols-2 gap-6 mb-8">
          <div class="bg-gradient-to-br from-primary to-orange-500 p-8 rounded-xl shadow-lg text-white">
            <h2 class="text-2xl font-bold mb-2">Start Selling</h2>
            <p class="mb-6 opacity-90">Add your first product and start reaching customers worldwide.</p>
            <button routerLink="/artisan/products" class="bg-white text-primary px-6 py-3 rounded-lg font-bold hover:bg-slate-100 transition-colors">
              Add Product
            </button>
          </div>

          <div class="bg-white dark:bg-slate-800 p-8 rounded-xl shadow-sm border border-slate-200 dark:border-slate-700">
            <h2 class="text-2xl font-bold mb-2">Complete Your Profile</h2>
            <p class="text-slate-600 dark:text-slate-400 mb-6">Tell your story and connect with customers.</p>
            <button routerLink="/artisan/profile" class="bg-primary text-white px-6 py-3 rounded-lg font-bold hover:bg-primary/90 transition-colors">
              Edit Profile
            </button>
          </div>
        </div>

        <!-- Recent Activity -->
        <div class="bg-white dark:bg-slate-800 rounded-xl shadow-sm border border-slate-200 dark:border-slate-700 p-6">
          <h2 class="text-xl font-bold mb-4">Recent Activity</h2>
          <div class="text-center py-12">
            <span class="material-symbols-outlined text-slate-300 dark:text-slate-600 text-6xl mb-4">inbox</span>
            <p class="text-slate-500 dark:text-slate-400">No recent activity yet</p>
            <p class="text-sm text-slate-400 dark:text-slate-500 mt-2">Your orders and updates will appear here</p>
          </div>
        </div>
      </div>
    </div>
  `
})
export class ArtisanDashboardComponent implements OnInit {
  userName: string = '';

  constructor(private authService: AuthService) {}

  ngOnInit() {
    const user = this.authService.getCurrentUser();
    this.userName = user?.firstName || 'Artisan';
  }
}
