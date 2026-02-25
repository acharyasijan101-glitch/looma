# Role-Based Navigation System

## Overview
Implemented a comprehensive role-based navigation system where different user roles see different menus and options.

## User Roles

### 1. Super Admin
**Navigation:**
- Dashboard
- Users (with Impersonate option)
  - All Users
  - Admins
  - Artisans
  - Customers
  - Impersonate
- Content
  - Products
  - Categories
  - Reviews
- Orders
  - All Orders
  - Pending
  - Refunds
- System
  - Roles & Permissions
  - Admin Hierarchy
  - Activity Logs
  - Settings
- Analytics

**Special Features:**
- Can impersonate any user
- Full system access
- Impersonation banner shown when active

### 2. Admin / Content Manager
**Navigation:**
- Dashboard
- Content
  - Products
  - Artisans
  - Reviews
- Orders
  - All Orders
  - Pending
- Users
- Analytics

**Features:**
- Content moderation
- Order management
- User management (limited)

### 3. Artisan Owner / Product Manager
**Navigation:**
- Dashboard
- My Products
- Orders
- Profile
- Analytics
- Payouts
- Browse (public marketplace)

**Features:**
- Manage own products
- View orders for their products
- Track earnings and payouts
- Update artisan profile

### 4. Buyer (Customer)
**Navigation:**
- Collections
- Artisans
- My Orders
- Wishlist
- Journal

**Features:**
- Browse and shop
- Track orders
- Save favorites
- Shopping cart visible

### 5. Public (Not Logged In)
**Navigation:**
- Collections
- Artisans
- Stories
- Origins

**Features:**
- Browse public content
- Sign In / Join buttons

## Implementation Files

### 1. AuthService (`auth.service.ts`)
Added methods:
- `hasRole(role)` - Check if user has specific role
- `isSuperAdmin()` - Check if Super Admin
- `isAdmin()` - Check if any admin role
- `isArtisanUser()` - Check if artisan
- `isBuyer()` - Check if buyer
- `getUserRole()` - Get primary role

### 2. NavigationService (`navigation.service.ts`)
Provides:
- `getNavigationItems()` - Returns role-specific navigation
- `getUserMenuItems()` - Returns user dropdown menu items
- Separate navigation configs for each role

### 3. HeaderComponent
Features:
- Dynamic navigation based on role
- User dropdown menu
- Impersonation banner
- Mobile responsive menu
- Role badge display

## Special Features

### Impersonation Banner
When Super Admin impersonates a user:
- Yellow banner appears at top
- Shows who is being impersonated
- "Stop Impersonation" button visible
- User menu shows stop impersonation option

### Conditional Elements
- Shopping cart only visible to buyers
- Admin panel link for admins
- Artisan dashboard link for artisans
- Role badge in user menu

### Mobile Support
- Hamburger menu for mobile
- Collapsible navigation sections
- Touch-friendly interface

## Usage Example

```typescript
// In any component
constructor(private authService: AuthService) {}

// Check role
if (this.authService.isSuperAdmin()) {
  // Show super admin features
}

if (this.authService.isArtisanUser()) {
  // Show artisan features
}

// Get current role
const role = this.authService.getUserRole();
```

## API Integration

The backend should return user roles in the login/register response:

```json
{
  "token": "...",
  "email": "admin@looma.com",
  "userId": "...",
  "firstName": "System",
  "lastName": "Administrator",
  "isArtisan": false,
  "roles": ["Super Admin"],
  "isImpersonating": false,
  "impersonatorId": null
}
```

## Next Steps

1. **Backend Integration:**
   - Update login endpoint to return user roles
   - Implement role-based API authorization
   - Add impersonation endpoints

2. **Create Admin Pages:**
   - Dashboard
   - User management
   - Impersonation interface
   - System settings

3. **Create Artisan Pages:**
   - Product management
   - Order tracking
   - Analytics dashboard
   - Payout management

4. **Route Guards:**
   - Implement role-based route guards
   - Redirect unauthorized users
   - Protect admin routes

## Testing

Test with different user roles:
- Super Admin: admin@looma.com / Admin123!
- Artisan: maria.santos@looma.com / Producer123!
- Create buyer account via registration

Each should see different navigation menus and have access to different features.
