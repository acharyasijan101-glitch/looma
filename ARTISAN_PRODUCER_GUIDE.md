# Artisan/Producer Login Guide

## 🎨 Artisan Login Credentials

All artisan accounts use the same password: **`Producer123!`**

### 1. Maria Santos (Master Weaver)
- **Email**: `maria.santos@looma.com`
- **Password**: `Producer123!`
- **Location**: Cusco, Peru
- **Specialty**: Traditional backstrap loom weaving

### 2. Luca Valastro (Master Potter)
- **Email**: `luca.valastro@looma.com`
- **Password**: `Producer123!`
- **Location**: Calabria, Italy
- **Specialty**: 6th generation Italian pottery

### 3. Elena Vasquez (Textile Artisan)
- **Email**: `elena.vasquez@looma.com`
- **Password**: `Producer123!`
- **Location**: Ayacucho, Peru
- **Specialty**: Textile crafts

### 4. Raj Patel (Metal Craftsman)
- **Email**: `raj.patel@looma.com`
- **Password**: `Producer123!`
- **Location**: Jaipur, India
- **Specialty**: Metal craftsmanship

### 5. Yuki Tanaka (Woodwork Master)
- **Email**: `yuki.tanaka@looma.com`
- **Password**: `Producer123!`
- **Location**: Kyoto, Japan
- **Specialty**: Traditional woodwork

---

## 🎯 Artisan Dashboard URLs

After logging in as an artisan, you'll have access to:

### Main Dashboard
- **URL**: http://localhost:4200/artisan/dashboard
- **Features**: Overview stats (products, orders, revenue)

### My Products
- **URL**: http://localhost:4200/artisan/products
- **Purpose**: Manage your product listings

### Orders
- **URL**: http://localhost:4200/artisan/orders
- **Purpose**: View and manage orders for your products

### Profile
- **URL**: http://localhost:4200/artisan/profile
- **Purpose**: Edit your artisan profile

### Analytics
- **URL**: http://localhost:4200/artisan/analytics
- **Purpose**: View sales analytics and insights

### Payouts
- **URL**: http://localhost:4200/artisan/payouts
- **Purpose**: Manage payment and payout information

### Browse
- **URL**: http://localhost:4200/explore
- **Purpose**: Browse the marketplace

---

## 📋 Artisan Navigation Menu

When logged in as an artisan, you'll see:

```
┌─────────────────────────────────┐
│ Dashboard                       │
│ My Products                     │
│ Orders                          │
│ Profile                         │
│ Analytics                       │
│ Payouts                         │
│ Browse                          │
└─────────────────────────────────┘
```

---

## 🧪 Testing Steps

1. **Login as Artisan**:
   ```
   Go to: http://localhost:4200/login
   Email: maria.santos@looma.com
   Password: Producer123!
   ```

2. **Verify Navigation Menu**:
   - Menu should show artisan-specific items
   - No admin options should be visible

3. **Test All Menu Items**:
   - Click "Dashboard" → Should show artisan dashboard with stats
   - Click "My Products" → Should load products page
   - Click "Orders" → Should load orders page
   - Click "Profile" → Should load profile page
   - Click "Analytics" → Should load analytics page
   - Click "Payouts" → Should load payouts page
   - Click "Browse" → Should load explore page

4. **Verify Role-Based Access**:
   - Try accessing admin URL: http://localhost:4200/admin/dashboard
   - Should be redirected or show access denied

---

## 🔄 Compare with Other Roles

### Super Admin Menu
- Dashboard, Users, Content, Orders, System, Analytics
- Can impersonate any user
- Full system access

### Artisan Menu (Current)
- Dashboard, My Products, Orders, Profile, Analytics, Payouts, Browse
- Limited to own products and orders
- No system administration

### Buyer Menu
- Collections, Artisans, My Orders, Wishlist, Journal
- Shopping-focused features
- No product management

---

## ✅ Current Status

**All artisan pages created and working!**

- ✅ Artisan Dashboard
- ✅ My Products
- ✅ Orders
- ✅ Profile
- ✅ Analytics
- ✅ Payouts
- ✅ Browse (uses existing explore page)

**All routes configured and tested!**

---

## 🎉 Ready to Test

1. Open http://localhost:4200/login
2. Login with any artisan credentials above
3. Navigate through all menu items
4. All pages should load without errors
5. Menu should stay visible on all pages

**Artisan dashboard is ready!** 🎨
