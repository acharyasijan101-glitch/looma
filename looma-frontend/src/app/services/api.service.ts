import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class ApiService {
  private apiUrl = environment.apiUrl;

  constructor(private http: HttpClient) {}

  // Helper method to get auth headers
  private getAuthHeaders(): HttpHeaders {
    const token = localStorage.getItem('token');
    return new HttpHeaders({
      'Authorization': token ? `Bearer ${token}` : ''
    });
  }

  // Authentication
  register(data: any): Observable<any> {
    return this.http.post(`${this.apiUrl}/auth/register`, data);
  }

  login(data: any): Observable<any> {
    return this.http.post(`${this.apiUrl}/auth/login`, data);
  }

  validateToken(): Observable<any> {
    return this.http.get(`${this.apiUrl}/auth/validate`, {
      headers: this.getAuthHeaders()
    });
  }

  // Products
  getProducts(): Observable<any> {
    return this.http.get(`${this.apiUrl}/products`);
  }

  getProduct(id: number): Observable<any> {
    return this.http.get(`${this.apiUrl}/products/${id}`);
  }

  getFeaturedProducts(): Observable<any> {
    return this.http.get(`${this.apiUrl}/products/featured`);
  }

  getProductsByCategory(category: string): Observable<any> {
    return this.http.get(`${this.apiUrl}/products/category/${category}`);
  }

  getProductsByArtisan(artisanId: number): Observable<any> {
    return this.http.get(`${this.apiUrl}/products/artisan/${artisanId}`);
  }

  createProduct(product: any): Observable<any> {
    return this.http.post(`${this.apiUrl}/products`, product, {
      headers: this.getAuthHeaders()
    });
  }

  updateProduct(id: number, product: any): Observable<any> {
    return this.http.put(`${this.apiUrl}/products/${id}`, product, {
      headers: this.getAuthHeaders()
    });
  }

  deleteProduct(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/products/${id}`, {
      headers: this.getAuthHeaders()
    });
  }

  // Artisans
  getArtisans(): Observable<any> {
    return this.http.get(`${this.apiUrl}/artisans`);
  }

  getArtisan(id: number): Observable<any> {
    return this.http.get(`${this.apiUrl}/artisans/${id}`);
  }

  getArtisanProducts(id: number): Observable<any> {
    return this.http.get(`${this.apiUrl}/artisans/${id}/products`);
  }

  followArtisan(id: number): Observable<any> {
    return this.http.post(`${this.apiUrl}/artisans/${id}/follow`, {}, {
      headers: this.getAuthHeaders()
    });
  }

  unfollowArtisan(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/artisans/${id}/follow`, {
      headers: this.getAuthHeaders()
    });
  }

  isFollowingArtisan(id: number): Observable<any> {
    return this.http.get(`${this.apiUrl}/artisans/${id}/is-following`, {
      headers: this.getAuthHeaders()
    });
  }

  // Cart (to be implemented in backend)
  getCart(): Observable<any> {
    return this.http.get(`${this.apiUrl}/cart`, {
      headers: this.getAuthHeaders()
    });
  }

  addToCart(productId: number, quantity: number): Observable<any> {
    return this.http.post(`${this.apiUrl}/cart`, { productId, quantity }, {
      headers: this.getAuthHeaders()
    });
  }

  updateCartItem(id: number, quantity: number): Observable<any> {
    return this.http.put(`${this.apiUrl}/cart/${id}`, { quantity }, {
      headers: this.getAuthHeaders()
    });
  }

  removeFromCart(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/cart/${id}`, {
      headers: this.getAuthHeaders()
    });
  }

  clearCart(): Observable<any> {
    return this.http.delete(`${this.apiUrl}/cart/clear`, {
      headers: this.getAuthHeaders()
    });
  }

  // Orders (to be implemented in backend)
  getOrders(): Observable<any> {
    return this.http.get(`${this.apiUrl}/orders`, {
      headers: this.getAuthHeaders()
    });
  }

  getOrder(id: number): Observable<any> {
    return this.http.get(`${this.apiUrl}/orders/${id}`, {
      headers: this.getAuthHeaders()
    });
  }

  createOrder(orderData: any): Observable<any> {
    return this.http.post(`${this.apiUrl}/orders`, orderData, {
      headers: this.getAuthHeaders()
    });
  }

  // Wishlist (to be implemented in backend)
  getWishlist(): Observable<any> {
    return this.http.get(`${this.apiUrl}/wishlist`, {
      headers: this.getAuthHeaders()
    });
  }

  addToWishlist(productId: number): Observable<any> {
    return this.http.post(`${this.apiUrl}/wishlist`, { productId }, {
      headers: this.getAuthHeaders()
    });
  }

  removeFromWishlist(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/wishlist/${id}`, {
      headers: this.getAuthHeaders()
    });
  }

  // Reviews (to be implemented in backend)
  getProductReviews(productId: number): Observable<any> {
    return this.http.get(`${this.apiUrl}/products/${productId}/reviews`);
  }

  createReview(review: any): Observable<any> {
    return this.http.post(`${this.apiUrl}/reviews`, review, {
      headers: this.getAuthHeaders()
    });
  }

  updateReview(id: number, review: any): Observable<any> {
    return this.http.put(`${this.apiUrl}/reviews/${id}`, review, {
      headers: this.getAuthHeaders()
    });
  }

  deleteReview(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/reviews/${id}`, {
      headers: this.getAuthHeaders()
    });
  }
}
