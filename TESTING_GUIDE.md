# Looma Application Testing Guide

## Quick Start

### Backend
```bash
cd looma-backend
dotnet run
```
Backend runs on: **http://localhost:5297**
Swagger UI: **http://localhost:5297/swagger**

### Frontend
```bash
cd looma-frontend
ng serve
```
Frontend runs on: **http://localhost:4200**

---

## Test Credentials

### Super Admin (Level 1)
- Email: `admin@looma.com`
- Password: `Admin123!`
- Can impersonate anyone
- Full system access

### Admin (Level 2)
- Email: `manager@looma.com`
- Password: `Manager123!`
- Can impersonate Level 3+ users

### Artisan Users (Level 3)
1. Maria Santos
   - Email: `maria.santos@looma.com`
   - Password: `Producer123!`
   
2. Juan Rodriguez
   - Email: `juan.rodriguez@looma.com`
   - Password: `Producer123!`

3. Fatima Hassan
   - Email: `fatima.hassan@looma.com`
   - Password: `Producer123!`

4. Raj Patel
   - Email: `raj.patel@looma.com`
   - Password: `Producer123!`

5. Elena Popov
   - Email: `elena.popov@looma.com`
   - Password: `Producer123!`

### Regular Buyer
- Email: `buyer@looma.com`
- Password: `Buyer123!`

---

## All Frontend URLs

### Public Pages
- **Home**: http://localhost:4200/
- **Explore**: http://localhost:4200/explore
- **Browse Artisans**: http://localhost:4200/artisans
- **Product Detail**: http://localhost:4200/product/:id (e.g., /product/1)
- **Artisan Profile**: http://localhost:4200/artisan/:id (e.g., /artisan/1)

### Authentication Pages
- **Login**: http://localhost:4200/login
- **Register**: http://localhost:4200/register

### User Pages (Requires Login)
- **Shopping Cart**: http://localhost:4200/cart
- **Journal**: http://localhost:4200/journal
- **Order Confirmation**: http://localhost:4200/order-confirmation

### Admin Pages (Requires Admin Role)
- **Roles Management**: http://localhost:4200/admin/roles

---

## Role-Based Navigation Menus

### Super Admin Menu
- Dashboard
- Users
- Roles & Permissions
- Artisans
- Products
- Orders
- Reports
- Settings
- Impersonate User (dropdown)

### Admin Menu
- Dashboard
- Users
- Artisans
- Products
- Orders
- Reports
- Impersonate User (dropdown)

### Artisan Owner Menu
- My Shop
- My Products
- Orders
- Analytics
- Profile

### Buyer Menu
- Explore
- Artisans
- Cart
- Orders
- Wishlist
- Profile

### Public (Not Logged In) Menu
- Explore
- Artisans
- About
- Login
- Register

---

## Testing Scenarios

### 1. Test Role-Based Navigation
1. Login as Super Admin (`admin@looma.com`)
2. Verify you see the full admin menu
3. Logout
4. Login as Artisan (`maria.santos@looma.com`)
5. Verify you see the artisan menu
6. Logout
7. Login as Buyer (`buyer@looma.com`)
8. Verify you see the buyer menu

### 2. Test Impersonation
1. Login as Super Admin (`admin@looma.com`)
2. Click "Impersonate User" in the menu
3. Select a user to impersonate
4. Verify the impersonation banner appears
5. Verify the menu changes to match the impersonated user's role
6. Click "Stop Impersonating" to return to Super Admin

### 3. Test Roles & Permissions Management
1. Login as Super Admin
2. Navigate to http://localhost:4200/admin/roles
3. View all roles
4. Click "Create Role" to add a new role
5. Select permissions from different categories
6. Save the role
7. Edit an existing role
8. Try to delete a system role (should be prevented)
9. Delete a custom role

### 4. Test Product Browsing
1. Visit http://localhost:4200/
2. Browse featured products
3. Click on a product to view details
4. Add product to cart (requires login)
5. View cart
6. Update quantities
7. Remove items

### 5. Test Artisan Features
1. Visit http://localhost:4200/artisans
2. Browse all artisans
3. Click on an artisan to view profile
4. Follow/unfollow artisan (requires login)
5. View artisan's products

### 6. Test Search & Explore
1. Visit http://localhost:4200/explore
2. Use search bar
3. Filter by category
4. Filter by region
5. View recent searches

---

## API Endpoints (Backend)

### Authentication
- POST `/api/auth/register` - Register new user
- POST `/api/auth/login` - Login
- POST `/api/auth/impersonate` - Start impersonation
- POST `/api/auth/stop-impersonation` - Stop impersonation

### Roles & Permissions
- GET `/api/roles` - Get all roles
- GET `/api/roles/{id}` - Get role by ID
- POST `/api/roles` - Create role
- PUT `/api/roles/{id}` - Update role
- DELETE `/api/roles/{id}` - Delete role
- GET `/api/permissions` - Get all permissions

### Products
- GET `/api/products` - Get all products
- GET `/api/products/{id}` - Get product by ID
- POST `/api/products` - Create product
- PUT `/api/products/{id}` - Update product
- DELETE `/api/products/{id}` - Delete product

### Artisans
- GET `/api/artisans` - Get all artisans
- GET `/api/artisans/{id}` - Get artisan by ID
- POST `/api/artisans/{id}/follow` - Follow artisan
- DELETE `/api/artisans/{id}/follow` - Unfollow artisan

### Cart
- GET `/api/cart` - Get user's cart
- POST `/api/cart` - Add item to cart
- PUT `/api/cart/{id}` - Update cart item
- DELETE `/api/cart/{id}` - Remove from cart

### Orders
- GET `/api/orders` - Get user's orders
- GET `/api/orders/{id}` - Get order by ID
- POST `/api/orders` - Create order

---

## Known Issues

### Checkout Page
- Currently disabled due to template errors
- Route commented out in `app.routes.ts`
- Needs fixing before enabling

---

## Development Notes

### Architecture
- Backend: ASP.NET Core 8.0 with Entity Framework Core
- Frontend: Angular 19 with Tailwind CSS
- Database: SQL Server (LocalDB)
- Authentication: JWT tokens

### Key Features Implemented
✅ Hierarchical impersonation system
✅ Role-based access control (RBAC)
✅ Dynamic navigation based on user role
✅ Roles & permissions management UI
✅ Admin hierarchy with 3 levels
✅ 5 roles with 36 permissions across 7 categories
✅ Seed data with test users

### Next Steps
- Fix checkout page template errors
- Add more admin pages (users, reports, etc.)
- Implement order processing
- Add payment integration
- Build artisan dashboard
- Add analytics and reporting
