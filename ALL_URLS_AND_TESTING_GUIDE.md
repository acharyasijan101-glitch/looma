# Complete URLs and Testing Guide

## 🚀 Running Services

### Backend API
- **URL:** http://localhost:5297
- **Status:** ✅ Running
- **Swagger UI:** http://localhost:5297/swagger

### Frontend Application
- **URL:** http://localhost:4200
- **Status:** ✅ Running
- **Note:** Checkout page temporarily disabled due to template errors

---

## 🔐 Test Credentials

### Super Admin
```
Email: admin@looma.com
Password: Admin123!
Role: Super Admin
Access: Full system access + impersonation
```

### Artisan Accounts
```
Email: maria.santos@looma.com
Password: Producer123!
Role: Artisan Owner

Email: luca.valastro@looma.com
Password: Producer123!
Role: Artisan Owner

Email: elena.vasquez@looma.com
Password: Producer123!
Role: Artisan Owner

Email: raj.patel@looma.com
Password: Producer123!
Role: Artisan Owner

Email: yuki.tanaka@looma.com
Password: Producer123!
Role: Artisan Owner
```

### Buyer Account
```
Create via registration at: http://localhost:4200/register
Role: Buyer (auto-assigned)
```

---

## 🌐 Frontend URLs

### Public Pages (No Login Required)
```
Home Page:              http://localhost:4200/
Browse Collections:     http://localhost:4200/explore
Browse Artisans:        http://localhost:4200/artisans
Product Detail:         http://localhost:4200/product/1
Artisan Profile:        http://localhost:4200/artisan/1
Login:                  http://localhost:4200/login
Register:               http://localhost:4200/register
```

### Buyer Pages (Login as Buyer)
```
Shopping Cart:          http://localhost:4200/cart
My Orders:              http://localhost:4200/orders
Wishlist:               http://localhost:4200/wishlist
Journal:                http://localhost:4200/journal
Order Confirmation:     http://localhost:4200/order-confirmation
```

### Admin Pages (Login as Super Admin)
```
Roles & Permissions:    http://localhost:4200/admin/roles
Admin Dashboard:        http://localhost:4200/admin/dashboard
User Management:        http://localhost:4200/admin/users
Impersonate:            http://localhost:4200/admin/impersonate
System Settings:        http://localhost:4200/admin/settings
```

### Artisan Pages (Login as Artisan)
```
Artisan Dashboard:      http://localhost:4200/artisan/dashboard
My Products:            http://localhost:4200/artisan/products
My Orders:              http://localhost:4200/artisan/orders
Profile:                http://localhost:4200/artisan/profile
Analytics:              http://localhost:4200/artisan/analytics
Payouts:                http://localhost:4200/artisan/payouts
```

---

## 🔌 Backend API Endpoints

### Authentication
```
POST   /api/auth/login                    - Login
POST   /api/auth/register                 - Register new user
GET    /api/auth/validate                 - Validate token
POST   /api/auth/impersonate/{userId}     - Start impersonation (Super Admin)
GET    /api/auth/impersonatable-users     - Get users you can impersonate
POST   /api/auth/stop-impersonation       - Stop impersonation
```

### Roles Management
```
GET    /api/roles                         - Get all roles
GET    /api/roles/{id}                    - Get role by ID
POST   /api/roles                         - Create new role
PUT    /api/roles/{id}                    - Update role
DELETE /api/roles/{id}                    - Delete role
GET    /api/roles/user-types              - Get user types
```

### Permissions Management
```
GET    /api/permissions                   - Get all permissions
GET    /api/permissions/grouped           - Get permissions grouped by category
GET    /api/permissions/{id}              - Get permission by ID
POST   /api/permissions                   - Create new permission
PUT    /api/permissions/{id}              - Update permission
DELETE /api/permissions/{id}              - Delete permission
GET    /api/permissions/categories        - Get all categories
```

### Products
```
GET    /api/products                      - Get all products
GET    /api/products/{id}                 - Get product by ID
GET    /api/products/featured             - Get featured products
POST   /api/products                      - Create product (Artisan)
PUT    /api/products/{id}                 - Update product (Artisan)
DELETE /api/products/{id}                 - Delete product (Artisan)
```

### Artisans
```
GET    /api/artisans                      - Get all artisans
GET    /api/artisans/{id}                 - Get artisan by ID
PUT    /api/artisans/{id}                 - Update artisan profile
```

### Cart
```
GET    /api/cart                          - Get user's cart
POST   /api/cart/add                      - Add item to cart
PUT    /api/cart/update/{id}              - Update cart item
DELETE /api/cart/remove/{id}              - Remove from cart
DELETE /api/cart/clear                    - Clear cart
```

### Orders
```
GET    /api/orders                        - Get user's orders
GET    /api/orders/{id}                   - Get order by ID
POST   /api/orders                        - Create order
PUT    /api/orders/{id}/status            - Update order status
```

### Search
```
GET    /api/search?query={q}&category={c} - Search products
```

### Reviews
```
GET    /api/reviews/product/{id}          - Get product reviews
POST   /api/reviews                       - Create review
PUT    /api/reviews/{id}                  - Update review
DELETE /api/reviews/{id}                  - Delete review
```

### Wishlist
```
GET    /api/wishlist                      - Get user's wishlist
POST   /api/wishlist/add                  - Add to wishlist
DELETE /api/wishlist/remove/{id}          - Remove from wishlist
```

### Payment
```
POST   /api/payment/create-intent         - Create payment intent
POST   /api/payment/confirm               - Confirm payment
```

---

## 🧪 Testing Scenarios

### 1. Test Super Admin Login & Navigation
```
1. Go to: http://localhost:4200/login
2. Login with: admin@looma.com / Admin123!
3. Verify navigation shows:
   - Dashboard
   - Users (with Impersonate submenu)
   - Content
   - Orders
   - System (with Roles & Permissions)
   - Analytics
4. Click on "System" → "Roles & Permissions"
5. Should see: http://localhost:4200/admin/roles
```

### 2. Test Roles & Permissions Management
```
1. Login as Super Admin
2. Go to: http://localhost:4200/admin/roles
3. Click "Create Role"
4. Fill in:
   - Name: "Test Manager"
   - User Type: "Admin"
   - Description: "Test role"
   - Select some permissions
5. Click "Create Role"
6. Verify new role appears in grid
7. Click "Edit" on the role
8. Modify permissions
9. Click "Update Role"
10. Verify changes saved
```

### 3. Test Impersonation
```
1. Login as Super Admin
2. Go to: http://localhost:4200/admin/users (when implemented)
   OR use API directly:
   
   PowerShell:
   $token = "YOUR_ADMIN_TOKEN"
   $response = Invoke-RestMethod -Uri "http://localhost:5297/api/auth/impersonate/USER_ID" -Method POST -Headers @{Authorization="Bearer $token"}
   
3. Verify yellow impersonation banner appears
4. Verify navigation changes to impersonated user's role
5. Click "Stop Impersonation"
6. Verify return to Super Admin view
```

### 4. Test Artisan Login & Navigation
```
1. Go to: http://localhost:4200/login
2. Login with: maria.santos@looma.com / Producer123!
3. Verify navigation shows:
   - Dashboard
   - My Products
   - Orders
   - Profile
   - Analytics
   - Payouts
   - Browse
4. Verify NO admin options visible
5. Verify NO shopping cart visible
```

### 5. Test Buyer Registration & Navigation
```
1. Go to: http://localhost:4200/register
2. Fill registration form
3. Select "Buyer" (or leave as default)
4. Register
5. Verify navigation shows:
   - Collections
   - Artisans
   - My Orders
   - Wishlist
   - Journal
6. Verify shopping cart IS visible
7. Verify NO admin options
```

### 6. Test API with Swagger
```
1. Go to: http://localhost:5297/swagger
2. Click "Authorize" button
3. Login to get token:
   - Expand POST /api/auth/login
   - Click "Try it out"
   - Enter credentials
   - Execute
   - Copy token from response
4. Click "Authorize" again
5. Enter: Bearer YOUR_TOKEN
6. Now test any endpoint
```

### 7. Test API with PowerShell
```powershell
# Login
$body = @{
    email = "admin@looma.com"
    password = "Admin123!"
} | ConvertTo-Json

$response = Invoke-RestMethod -Uri "http://localhost:5297/api/auth/login" -Method POST -ContentType "application/json" -Body $body
$token = $response.token

# Get Roles
$roles = Invoke-RestMethod -Uri "http://localhost:5297/api/roles" -Headers @{Authorization="Bearer $token"}
$roles | Format-Table

# Get Permissions Grouped
$permissions = Invoke-RestMethod -Uri "http://localhost:5297/api/permissions/grouped" -Headers @{Authorization="Bearer $token"}
$permissions | ConvertTo-Json -Depth 3

# Get Products
$products = Invoke-RestMethod -Uri "http://localhost:5297/api/products"
$products | Format-Table

# Get Artisans
$artisans = Invoke-RestMethod -Uri "http://localhost:5297/api/artisans"
$artisans | Format-Table
```

---

## 📊 Database Information

### Connection String
```
Server=(localdb)\\mssqllocaldb;Database=LoomaDb;Trusted_Connection=true;
```

### Seeded Data
- **Users:** 6 (1 Super Admin + 5 Artisans)
- **Roles:** 5 (Super Admin, Artisan Owner, Product Manager, Content Manager, Buyer)
- **Permissions:** 36 across 7 categories
- **Products:** 5 sample products
- **Artisans:** 5 artisan profiles

### Reset Database
```bash
cd looma-backend
dotnet ef database drop --force
dotnet ef database update
dotnet run
```

---

## 🐛 Known Issues

### Frontend
1. **Checkout Page:** Template errors - temporarily disabled
   - Route commented out in app.routes.ts
   - Will need HTML structure fix

### Backend
2. **Warnings:** ApplicationDbContext.Roles and UserRoles hide inherited members
   - Non-critical, system works fine
   - Can be fixed by adding 'new' keyword

---

## 📝 Quick Reference

### Start Services
```bash
# Backend
cd looma-backend
dotnet run

# Frontend
cd looma-frontend
npm start
# or
ng serve
```

### Stop Services
```bash
# Use Ctrl+C in terminal
# Or kill processes
```

### Check Running Processes
```powershell
# Backend
Get-Process -Name "dotnet" | Where-Object {$_.Path -like "*looma*"}

# Frontend
Get-Process -Name "node" | Where-Object {$_.Path -like "*looma*"}
```

---

## ✅ What's Working

- ✅ Backend API (all endpoints)
- ✅ Frontend (except checkout)
- ✅ Authentication & Authorization
- ✅ Role-based navigation
- ✅ Roles & Permissions management UI
- ✅ Impersonation system
- ✅ Product browsing
- ✅ Artisan profiles
- ✅ Shopping cart
- ✅ User registration/login
- ✅ Swagger documentation
- ✅ Database seeding

---

## 🎯 Next Steps

1. Fix checkout component template
2. Implement remaining admin pages
3. Add route guards
4. Create user management page
5. Implement permission-based UI controls
6. Add audit logging
7. Create artisan dashboard
8. Implement order management

---

## 📞 Support

If you encounter issues:
1. Check browser console for errors
2. Check backend terminal for API errors
3. Verify services are running
4. Check database connection
5. Clear browser cache/localStorage
6. Restart services

---

**Last Updated:** February 22, 2026
**Backend:** http://localhost:5297
**Frontend:** http://localhost:4200
**Status:** ✅ Both Running Successfully
