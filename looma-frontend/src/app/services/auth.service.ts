import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable, tap } from 'rxjs';
import { ApiService } from './api.service';

interface AuthUser {
  token: string;
  email: string;
  userId: string;
  firstName: string;
  lastName: string;
  isArtisan: boolean;
  expiresAt: Date;
  isImpersonating?: boolean;
  impersonatorId?: string;
  roles?: string[];
}

export type UserRole = 'Super Admin' | 'Admin' | 'Content Manager' | 'Artisan Owner' | 'Product Manager' | 'Buyer';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private currentUserSubject = new BehaviorSubject<AuthUser | null>(null);
  public currentUser$ = this.currentUserSubject.asObservable();

  constructor(private apiService: ApiService) {
    this.loadUserFromStorage();
  }

  private loadUserFromStorage(): void {
    const token = localStorage.getItem('token');
    const userStr = localStorage.getItem('user');
    
    if (token && userStr) {
      try {
        const user = JSON.parse(userStr);
        this.currentUserSubject.next(user);
      } catch (e) {
        this.logout();
      }
    }
  }

  register(data: any): Observable<any> {
    return this.apiService.register(data).pipe(
      tap(response => {
        this.setAuthData(response);
      })
    );
  }

  login(email: string, password: string): Observable<any> {
    return this.apiService.login({ email, password }).pipe(
      tap(response => {
        this.setAuthData(response);
      })
    );
  }

  logout(): void {
    localStorage.removeItem('token');
    localStorage.removeItem('user');
    this.currentUserSubject.next(null);
  }

  private setAuthData(response: AuthUser): void {
    localStorage.setItem('token', response.token);
    localStorage.setItem('user', JSON.stringify(response));
    this.currentUserSubject.next(response);
  }

  isAuthenticated(): boolean {
    const user = this.currentUserSubject.value;
    if (!user) return false;
    
    const expiresAt = new Date(user.expiresAt);
    return expiresAt > new Date();
  }

  getCurrentUser(): AuthUser | null {
    return this.currentUserSubject.value;
  }

  getToken(): string | null {
    return localStorage.getItem('token');
  }

  hasRole(role: UserRole): boolean {
    const user = this.currentUserSubject.value;
    return user?.roles?.includes(role) || false;
  }

  isSuperAdmin(): boolean {
    return this.hasRole('Super Admin');
  }

  isAdmin(): boolean {
    return this.hasRole('Super Admin') || this.hasRole('Admin') || this.hasRole('Content Manager');
  }

  isArtisanUser(): boolean {
    return this.hasRole('Artisan Owner') || this.hasRole('Product Manager');
  }

  isBuyer(): boolean {
    return this.hasRole('Buyer');
  }

  getUserRole(): UserRole | null {
    const user = this.currentUserSubject.value;
    if (!user?.roles || user.roles.length === 0) return null;
    
    // Return highest priority role
    if (user.roles.includes('Super Admin')) return 'Super Admin';
    if (user.roles.includes('Admin')) return 'Admin';
    if (user.roles.includes('Content Manager')) return 'Content Manager';
    if (user.roles.includes('Artisan Owner')) return 'Artisan Owner';
    if (user.roles.includes('Product Manager')) return 'Product Manager';
    if (user.roles.includes('Buyer')) return 'Buyer';
    
    return null;
  }
}
