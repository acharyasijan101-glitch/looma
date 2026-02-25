import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-journal',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="min-h-screen bg-background-light dark:bg-background-dark">
      <div class="max-w-7xl mx-auto px-6 py-12">
        <h1 class="text-4xl font-bold">My Looma Journal</h1>
        <p class="text-slate-600 dark:text-slate-400 mt-4">Coming soon...</p>
      </div>
    </div>
  `
})
export class JournalComponent {}
