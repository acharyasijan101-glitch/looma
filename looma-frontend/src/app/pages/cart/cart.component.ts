import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterModule } from '@angular/router';
import { ApiService } from '../../services/api.service';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-cart',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './cart.component.html',
  styleUrl: './cart.component.css'
})
export class CartComponent implements OnInit {
  cartItems: any[] = [];
  loading = true;
  subtotal = 0;
  shipping = 0;
  tax = 0;
  total = 0;

  constructor(
    private apiService: ApiService,
    private authService: AuthService,
    public router: Router
  ) {}

  ngOnInit() {
    if (!this.authService.isAuthenticated()) {
      this.router.navigate(['/login']);
      return;
    }
    this.loadCart();
  }

  loadCart() {
    this.loading = true;
    this.apiService.getCart().subscribe({
      next: (data) => {
        this.cartItems = data;
        this.calculateTotals();
        this.loading = false;
      },
      error: (err) => {
        console.error('Failed to load cart', err);
        this.loading = false;
      }
    });
  }

  calculateTotals() {
    this.subtotal = this.cartItems.reduce((sum, item) => sum + (item.product.price * item.quantity), 0);
    this.shipping = this.subtotal > 100 ? 0 : 18.50;
    this.tax = this.subtotal * 0.08;
    this.total = this.subtotal + this.shipping + this.tax;
  }

  updateQuantity(item: any, newQuantity: number) {
    if (newQuantity < 1) return;
    
    this.apiService.updateCartItem(item.id, newQuantity).subscribe({
      next: () => {
        item.quantity = newQuantity;
        this.calculateTotals();
      },
      error: (err) => {
        console.error('Failed to update quantity', err);
        alert('Failed to update quantity');
      }
    });
  }

  removeItem(item: any) {
    if (!confirm('Remove this item from cart?')) return;

    this.apiService.removeFromCart(item.id).subscribe({
      next: () => {
        this.cartItems = this.cartItems.filter(i => i.id !== item.id);
        this.calculateTotals();
      },
      error: (err) => {
        console.error('Failed to remove item', err);
        alert('Failed to remove item');
      }
    });
  }

  goToProduct(productId: number) {
    this.router.navigate(['/product', productId]);
  }
}
