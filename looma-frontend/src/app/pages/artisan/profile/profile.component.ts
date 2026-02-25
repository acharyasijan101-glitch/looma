import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-artisan-profile',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="min-h-screen bg-background-light dark:bg-background-dark">
      <div class="max-w-4xl mx-auto px-6 py-8">
        <div class="mb-8">
          <h1 class="text-3xl font-bold mb-2">My Profile</h1>
          <p class="text-slate-600 dark:text-slate-400">Manage your artisan profile and shop information</p>
        </div>

        <div class="bg-white dark:bg-slate-800 rounded-xl shadow-sm border border-slate-200 dark:border-slate-700 p-8">
          <h2 class="text-xl font-bold mb-6">Profile Settings</h2>
          <p class="text-slate-600 dark:text-slate-400">Profile editing coming soon...</p>
        </div>
      </div>
    </div>
  `
})
export class ArtisanProfileEditComponent {}
