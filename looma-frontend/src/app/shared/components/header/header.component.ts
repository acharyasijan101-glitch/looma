import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../../services/auth.service';
import { NavigationService, NavItem } from '../../../services/navigation.service';

@Component({
  selector: 'app-header',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './header.component.html',
  styleUrls: ['./header.component.scss']
})
export class HeaderComponent {
  cartItemCount = 2;
  showUserMenu = false;
  showMobileMenu = false;

  constructor(
    public authService: AuthService,
    public navService: NavigationService
  ) {}

  get isAuthenticated() {
    return this.authService.isAuthenticated();
  }

  get currentUser() {
    return this.authService.getCurrentUser();
  }

  get navigationItems(): NavItem[] {
    return this.navService.getNavigationItems();
  }

  get userMenuItems(): NavItem[] {
    return this.navService.getUserMenuItems();
  }

  get isImpersonating(): boolean {
    return this.currentUser?.isImpersonating || false;
  }

  logout() {
    this.authService.logout();
    this.showUserMenu = false;
  }

  toggleUserMenu() {
    this.showUserMenu = !this.showUserMenu;
  }

  toggleMobileMenu() {
    this.showMobileMenu = !this.showMobileMenu;
  }
}
