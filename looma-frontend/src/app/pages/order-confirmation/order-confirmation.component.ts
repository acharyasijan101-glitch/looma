import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-order-confirmation',
  standalone: true,
  imports: [CommonModule, RouterLink],
  template: `
    <div class="min-h-screen bg-background-light dark:bg-background-dark flex items-center justify-center p-8">
      <div class="max-w-2xl w-full bg-white dark:bg-slate-800 rounded-2xl shadow-2xl p-12 text-center">
        <!-- Success Icon -->
        <div class="mb-8">
          <div class="w-24 h-24 bg-green-100 dark:bg-green-900/30 rounded-full flex items-center justify-center mx-auto">
            <span class="material-symbols-outlined text-green-600 dark:text-green-400 text-5xl">check_circle</span>
          </div>
        </div>

        <!-- Thank You Message -->
        <h1 class="text-4xl font-bold mb-4">Thank You for Your Order!</h1>
        <p class="text-slate-600 dark:text-slate-400 text-lg mb-8">
          Your order has been confirmed and will be handcrafted with care by our artisans.
        </p>

        <!-- Order Details -->
        <div class="bg-primary/5 dark:bg-primary/10 rounded-xl p-6 mb-8">
          <div class="grid grid-cols-2 gap-4 text-left">
            <div>
              <p class="text-sm text-slate-500 dark:text-slate-400 mb-1">Order Number</p>
              <p class="font-bold text-lg">#LM-{{ orderNumber }}</p>
            </div>
            <div>
              <p class="text-sm text-slate-500 dark:text-slate-400 mb-1">Estimated Delivery</p>
              <p class="font-bold text-lg">{{ estimatedDelivery }}</p>
            </div>
          </div>
        </div>

        <!-- Impact Message -->
        <div class="bg-gradient-to-r from-primary/10 to-orange-500/10 rounded-xl p-6 mb-8">
          <h3 class="font-bold text-lg mb-2">Your Impact</h3>
          <p class="text-slate-600 dark:text-slate-400">
            Your purchase directly supports artisan families and helps preserve traditional craftsmanship for future generations.
          </p>
        </div>

        <!-- Actions -->
        <div class="flex flex-col sm:flex-row gap-4 justify-center">
          <button routerLink="/journal" class="bg-primary text-white px-8 py-3 rounded-lg font-bold hover:bg-primary/90 transition-colors">
            Track Your Order
          </button>
          <button routerLink="/" class="border-2 border-primary text-primary px-8 py-3 rounded-lg font-bold hover:bg-primary/5 transition-colors">
            Continue Shopping
          </button>
        </div>

        <!-- Email Confirmation -->
        <p class="text-sm text-slate-500 dark:text-slate-400 mt-8">
          A confirmation email has been sent to your inbox with order details.
        </p>
      </div>
    </div>
  `
})
export class OrderConfirmationComponent {
  orderNumber = Math.floor(100000 + Math.random() * 900000);
  estimatedDelivery = this.getEstimatedDelivery();

  private getEstimatedDelivery(): string {
    const date = new Date();
    date.setDate(date.getDate() + 14); // 2 weeks from now
    return date.toLocaleDateString('en-US', { month: 'long', day: 'numeric', year: 'numeric' });
  }
}
