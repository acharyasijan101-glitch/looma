import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: '',
    loadComponent: () => import('./pages/home/home.component').then(m => m.HomeComponent)
  },
  {
    path: 'product/:id',
    loadComponent: () => import('./pages/product-detail/product-detail.component').then(m => m.ProductDetailComponent)
  },
  {
    path: 'artisans',
    loadComponent: () => import('./pages/browse-artisans/browse-artisans.component').then(m => m.BrowseArtisansComponent)
  },
  {
    path: 'explore',
    loadComponent: () => import('./pages/explore/explore.component').then(m => m.ExploreComponent)
  },
  {
    path: 'cart',
    loadComponent: () => import('./pages/cart/cart.component').then(m => m.CartComponent)
  },
  // Temporarily disabled due to template errors
  // {
  //   path: 'checkout',
  //   loadComponent: () => import('./pages/checkout/checkout.component').then(m => m.CheckoutComponent)
  // },
  {
    path: 'order-confirmation',
    loadComponent: () => import('./pages/order-confirmation/order-confirmation.component').then(m => m.OrderConfirmationComponent)
  },
  {
    path: 'journal',
    loadComponent: () => import('./pages/journal/journal.component').then(m => m.JournalComponent)
  },
  {
    path: 'login',
    loadComponent: () => import('./pages/auth/login/login.component').then(m => m.LoginComponent)
  },
  {
    path: 'register',
    loadComponent: () => import('./pages/auth/register/register.component').then(m => m.RegisterComponent)
  },
  // Admin Routes
  // Admin Routes
  {
    path: 'admin/dashboard',
    loadComponent: () => import('./pages/admin/dashboard/dashboard.component').then(m => m.DashboardComponent)
  },
  {
    path: 'admin/users',
    loadComponent: () => import('./pages/admin/users/users.component').then(m => m.UsersComponent)
  },
  {
    path: 'admin/users/admins',
    loadComponent: () => import('./pages/admin/users/admins.component').then(m => m.AdminsComponent)
  },
  {
    path: 'admin/users/artisans',
    loadComponent: () => import('./pages/admin/users/artisans.component').then(m => m.ArtisansAdminComponent)
  },
  {
    path: 'admin/users/customers',
    loadComponent: () => import('./pages/admin/users/customers.component').then(m => m.CustomersComponent)
  },
  {
    path: 'admin/impersonate',
    loadComponent: () => import('./pages/admin/impersonate/impersonate.component').then(m => m.ImpersonateComponent)
  },
  {
    path: 'admin/products',
    loadComponent: () => import('./pages/admin/products/products.component').then(m => m.ProductsAdminComponent)
  },
  {
    path: 'admin/categories',
    loadComponent: () => import('./pages/admin/categories/categories.component').then(m => m.CategoriesComponent)
  },
  {
    path: 'admin/reviews',
    loadComponent: () => import('./pages/admin/reviews/reviews.component').then(m => m.ReviewsAdminComponent)
  },
  {
    path: 'admin/orders',
    loadComponent: () => import('./pages/admin/orders/orders.component').then(m => m.OrdersAdminComponent)
  },
  {
    path: 'admin/orders/pending',
    loadComponent: () => import('./pages/admin/orders/pending.component').then(m => m.PendingOrdersComponent)
  },
  {
    path: 'admin/orders/refunds',
    loadComponent: () => import('./pages/admin/orders/refunds.component').then(m => m.RefundsComponent)
  },
  {
    path: 'admin/roles',
    loadComponent: () => import('./pages/admin/roles/roles.component').then(m => m.RolesComponent)
  },
  {
    path: 'admin/hierarchy',
    loadComponent: () => import('./pages/admin/hierarchy/hierarchy.component').then(m => m.HierarchyComponent)
  },
  {
    path: 'admin/logs',
    loadComponent: () => import('./pages/admin/logs/logs.component').then(m => m.LogsComponent)
  },
  {
    path: 'admin/settings',
    loadComponent: () => import('./pages/admin/settings/settings.component').then(m => m.SettingsAdminComponent)
  },
  {
    path: 'admin/analytics',
    loadComponent: () => import('./pages/admin/analytics/analytics.component').then(m => m.AnalyticsComponent)
  },
  // Artisan Routes
  {
    path: 'artisan/dashboard',
    loadComponent: () => import('./pages/artisan/dashboard/dashboard.component').then(m => m.ArtisanDashboardComponent)
  },
  {
    path: 'artisan/products',
    loadComponent: () => import('./pages/artisan/products/products.component').then(m => m.ArtisanProductsComponent)
  },
  {
    path: 'artisan/products/create',
    loadComponent: () => import('./pages/artisan/products/create-product.component').then(m => m.CreateProductComponent)
  },
  {
    path: 'artisan/orders',
    loadComponent: () => import('./pages/artisan/orders/orders.component').then(m => m.ArtisanOrdersComponent)
  },
  {
    path: 'artisan/profile',
    loadComponent: () => import('./pages/artisan/profile/profile.component').then(m => m.ArtisanProfileEditComponent)
  },
  {
    path: 'artisan/analytics',
    loadComponent: () => import('./pages/artisan/analytics/analytics.component').then(m => m.ArtisanAnalyticsComponent)
  },
  {
    path: 'artisan/payouts',
    loadComponent: () => import('./pages/artisan/payouts/payouts.component').then(m => m.ArtisanPayoutsComponent)
  },
  // Public artisan profile (must be AFTER specific artisan routes)
  {
    path: 'artisan/:id',
    loadComponent: () => import('./pages/artisan-profile/artisan-profile.component').then(m => m.ArtisanProfileComponent)
  },
  {
    path: '**',
    redirectTo: ''
  }
];
