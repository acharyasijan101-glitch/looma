import { Injectable } from '@angular/core';
import { AuthService, UserRole } from './auth.service';

export interface NavItem {
  label: string;
  route?: string;
  icon?: string;
  children?: NavItem[];
  roles?: UserRole[];
  badge?: number;
}

@Injectable({
  providedIn: 'root'
})
export class NavigationService {
  constructor(private authService: AuthService) {}

  getNavigationItems(): NavItem[] {
    const userRole = this.authService.getUserRole();
    
    if (!userRole) {
      return this.getPublicNavigation();
    }

    switch (userRole) {
      case 'Super Admin':
        return this.getSuperAdminNavigation();
      case 'Admin':
      case 'Content Manager':
        return this.getAdminNavigation();
      case 'Artisan Owner':
      case 'Product Manager':
        return this.getArtisanNavigation();
      case 'Buyer':
      default:
        return this.getBuyerNavigation();
    }
  }

  private getPublicNavigation(): NavItem[] {
    return [
      { label: 'Collections', route: '/explore', icon: 'grid_view' },
      { label: 'Artisans', route: '/artisans', icon: 'palette' },
      { label: 'Stories', route: '/stories', icon: 'auto_stories' },
      { label: 'Origins', route: '/origins', icon: 'public' }
    ];
  }

  private getSuperAdminNavigation(): NavItem[] {
    return [
      { label: 'Dashboard', route: '/admin/dashboard', icon: 'dashboard' },
      { 
        label: 'Users', 
        icon: 'group',
        children: [
          { label: 'All Users', route: '/admin/users' },
          { label: 'Admins', route: '/admin/users/admins' },
          { label: 'Artisans', route: '/admin/users/artisans' },
          { label: 'Customers', route: '/admin/users/customers' },
          { label: 'Impersonate', route: '/admin/impersonate', icon: 'swap_horiz' }
        ]
      },
      {
        label: 'Content',
        icon: 'inventory_2',
        children: [
          { label: 'Products', route: '/admin/products' },
          { label: 'Categories', route: '/admin/categories' },
          { label: 'Reviews', route: '/admin/reviews' }
        ]
      },
      {
        label: 'Orders',
        icon: 'shopping_cart',
        children: [
          { label: 'All Orders', route: '/admin/orders' },
          { label: 'Pending', route: '/admin/orders/pending' },
          { label: 'Refunds', route: '/admin/orders/refunds' }
        ]
      },
      {
        label: 'System',
        icon: 'settings',
        children: [
          { label: 'Roles & Permissions', route: '/admin/roles' },
          { label: 'Admin Hierarchy', route: '/admin/hierarchy' },
          { label: 'Activity Logs', route: '/admin/logs' },
          { label: 'Settings', route: '/admin/settings' }
        ]
      },
      { label: 'Analytics', route: '/admin/analytics', icon: 'analytics' }
    ];
  }

  private getAdminNavigation(): NavItem[] {
    return [
      { label: 'Dashboard', route: '/admin/dashboard', icon: 'dashboard' },
      {
        label: 'Content',
        icon: 'inventory_2',
        children: [
          { label: 'Products', route: '/admin/products' },
          { label: 'Artisans', route: '/admin/artisans' },
          { label: 'Reviews', route: '/admin/reviews' }
        ]
      },
      {
        label: 'Orders',
        icon: 'shopping_cart',
        children: [
          { label: 'All Orders', route: '/admin/orders' },
          { label: 'Pending', route: '/admin/orders/pending' }
        ]
      },
      { label: 'Users', route: '/admin/users', icon: 'group' },
      { label: 'Analytics', route: '/admin/analytics', icon: 'analytics' }
    ];
  }

  private getArtisanNavigation(): NavItem[] {
    return [
      { label: 'Dashboard', route: '/artisan/dashboard', icon: 'dashboard' },
      { label: 'My Products', route: '/artisan/products', icon: 'inventory_2' },
      { label: 'Orders', route: '/artisan/orders', icon: 'shopping_cart' },
      { label: 'Profile', route: '/artisan/profile', icon: 'person' },
      { label: 'Analytics', route: '/artisan/analytics', icon: 'analytics' },
      { label: 'Payouts', route: '/artisan/payouts', icon: 'payments' },
      { label: 'Browse', route: '/explore', icon: 'explore' }
    ];
  }

  private getBuyerNavigation(): NavItem[] {
    return [
      { label: 'Collections', route: '/explore', icon: 'grid_view' },
      { label: 'Artisans', route: '/artisans', icon: 'palette' },
      { label: 'My Orders', route: '/orders', icon: 'receipt_long' },
      { label: 'Wishlist', route: '/wishlist', icon: 'favorite' },
      { label: 'Journal', route: '/journal', icon: 'book' }
    ];
  }

  getUserMenuItems(): NavItem[] {
    const userRole = this.authService.getUserRole();
    const user = this.authService.getCurrentUser();
    
    const baseItems: NavItem[] = [
      { label: 'Profile', route: '/profile', icon: 'person' },
      { label: 'Settings', route: '/settings', icon: 'settings' }
    ];

    if (user?.isImpersonating) {
      baseItems.unshift({
        label: 'Stop Impersonation',
        route: '/admin/stop-impersonate',
        icon: 'logout'
      });
    }

    if (userRole === 'Super Admin' || userRole === 'Admin') {
      baseItems.push({
        label: 'Admin Panel',
        route: '/admin/dashboard',
        icon: 'admin_panel_settings'
      });
    }

    if (userRole === 'Artisan Owner' || userRole === 'Product Manager') {
      baseItems.push({
        label: 'Artisan Dashboard',
        route: '/artisan/dashboard',
        icon: 'store'
      });
    }

    return baseItems;
  }
}
