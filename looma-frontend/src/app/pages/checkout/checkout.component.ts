import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { ApiService } from '../../services/api.service';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-checkout',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './checkout.component.html',
  styleUrl: './checkout.component.css'
})
export class CheckoutComponent implements OnInit {
  shippingInfo = {
    firstName: '',
    lastName: '',
    address: '',
    city: '',
    zipCode: '',
    phone: ''
  };

  paymentInfo = {
    cardNumber: '',
    expirationDate: '',
    cvv: ''
  };

  shippingMethod = 'standard';
  submitting = false;
  subtotal = 0;
  tax = 0;
  total = 0;

  constructor(
    private apiService: ApiService,
    private authService: AuthService,
    private router: Router
  ) {}

  ngOnInit() {
    if (!this.authService.isAuthenticated()) {
      this.router.navigate(['/login']);
      return;
    }
    this.loadCartSummary();
  }

  loadCartSummary() {
    this.apiService.getCart().subscribe({
      next: (data) => {
        this.subtotal = data.reduce((sum: number, item: any) => sum + (item.product.price * item.quantity), 0);
        this.calculateTotals();
      },
      error: (err) => {
        console.error('Failed to load cart', err);
      }
    });
  }

  calculateTotals() {
    const shipping = this.shippingMethod === 'express' ? 15 : 0;
    this.tax = this.subtotal * 0.08;
    this.total = this.subtotal + shipping + this.tax;
  }

  submitOrder() {
    this.submitting = true;

    const orderData = {
      shippingInfo: this.shippingInfo,
      shippingMethod: this.shippingMethod,
      paymentInfo: {
        // In production, use Stripe or similar payment processor
        last4: this.paymentInfo.cardNumber.slice(-4)
      },
      total: this.total
    };

    this.apiService.createOrder(orderData).subscribe({
      next: (order) => {
        this.submitting = false;
        this.router.navigate(['/order-confirmation'], { 
          queryParams: { orderId: order.id } 
        });
      },
      error: (err) => {
        this.submitting = false;
        alert('Failed to process order. Please try again.');
        console.error(err);
      }
    });
  }
}
