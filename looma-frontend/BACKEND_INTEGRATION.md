# Looma Frontend - Backend Integration Guide

## ✅ Integration Complete!

The Angular frontend is now fully connected to the .NET backend API.

---

## 🔌 What Was Integrated

### 1. Environment Configuration ✅
- **Development**: `src/environments/environment.ts`
  - API URL: `http://localhost:5297/api`
- **Production**: `src/environments/environment.prod.ts`
  - API URL: Configurable for production

### 2. Services Created ✅

#### ApiService (`src/app/services/api.service.ts`)
Complete API integration with all backend endpoints:

**Authentication**:
- `register(data)` - Register new user
- `login(data)` - Login user
- `validateToken()` - Validate JWT token

**Products**:
- `getProducts()` - Get all products
- `getProduct(id)` - Get product by ID
- `getFeaturedProducts()` - Get featured products
- `getProductsByCategory(category)` - Filter by category
- `getProductsByArtisan(artisanId)` - Get artisan's products
- `createProduct(product)` - Create product (auth required)
- `updateProduct(id, product)` - Update product (auth required)
- `deleteProduct(id)` - Delete product (auth required)

**Artisans**:
- `getArtisans()` - Get all artisans
- `getArtisan(id)` - Get artisan by ID
- `getArtisanProducts(id)` - Get artisan's products
- `followArtisan(id)` - Follow artisan (auth required)
- `unfollowArtisan(id)` - Unfollow artisan (auth required)
- `isFollowingArtisan(id)` - Check follow status (auth required)

**Cart** (Backend endpoints to be implemented):
- `getCart()` - Get user's cart
- `addToCart(productId, quantity)` - Add to cart
- `updateCartItem(id, quantity)` - Update quantity
- `removeFromCart(id)` - Remove item
- `clearCart()` - Clear cart

**Orders** (Backend endpoints to be implemented):
- `getOrders()` - Get user's orders
- `getOrder(id)` - Get order by ID
- `createOrder(orderData)` - Create order

**Wishlist** (Backend endpoints to be implemented):
- `getWishlist()` - Get wishlist
- `addToWishlist(productId)` - Add to wishlist
- `removeFromWishlist(id)` - Remove from wishlist

**Reviews** (Backend endpoints to be implemented):
- `getProductReviews(productId)` - Get reviews
- `createReview(review)` - Create review
- `updateReview(id, review)` - Update review
- `deleteReview(id)` - Delete review

#### AuthService (`src/app/services/auth.service.ts`)
Authentication state management:
- `register(data)` - Register and store token
- `login(email, password)` - Login and store token
- `logout()` - Clear authentication
- `isAuthenticated()` - Check auth status
- `getCurrentUser()` - Get current user
- `getToken()` - Get JWT token
- `currentUser$` - Observable for auth state

### 3. Components Updated ✅

#### Home Component
- ✅ Loads featured products from API
- ✅ Fallback to static data if API fails
- ✅ Error handling with user feedback
- ✅ Loading states

#### Artisan Profile Component
- ✅ Loads artisan data from API
- ✅ Displays artisan products
- ✅ Follow/Unfollow functionality
- ✅ Authentication check
- ✅ Loading and error states
- ✅ Verified badge display

---

## 🚀 How It Works

### API Communication Flow

```
┌─────────────────┐
│  Angular App    │
│  (Frontend)     │
└────────┬────────┘
         │
         │ HTTP Requests
         │ (with JWT token)
         │
         ▼
┌─────────────────┐
│  ApiService     │
│  - Handles all  │
│    API calls    │
│  - Adds auth    │
│    headers      │
└────────┬────────┘
         │
         │ HTTP/HTTPS
         │
         ▼
┌─────────────────┐
│  .NET Backend   │
│  localhost:5297 │
│  - Validates    │
│    JWT tokens   │
│  - Returns data │
└─────────────────┘
```

### Authentication Flow

```
1. User Login
   ↓
2. Frontend sends credentials to /api/auth/login
   ↓
3. Backend validates and returns JWT token
   ↓
4. Frontend stores token in localStorage
   ↓
5. AuthService updates currentUser$ observable
   ↓
6. All subsequent API calls include token in headers
   ↓
7. Backend validates token for protected endpoints
```

---

## 📝 Usage Examples

### 1. Using ApiService in Components

```typescript
import { Component, OnInit } from '@angular/core';
import { ApiService } from '../../services/api.service';

export class MyComponent implements OnInit {
  products: any[] = [];
  loading = true;

  constructor(private apiService: ApiService) {}

  ngOnInit() {
    this.apiService.getProducts().subscribe({
      next: (data) => {
        this.products = data;
        this.loading = false;
      },
      error: (err) => {
        console.error('Error:', err);
        this.loading = false;
      }
    });
  }
}
```

### 2. Using AuthService

```typescript
import { Component } from '@angular/core';
import { AuthService } from '../../services/auth.service';

export class LoginComponent {
  constructor(private authService: AuthService) {}

  login(email: string, password: string) {
    this.authService.login(email, password).subscribe({
      next: (response) => {
        console.log('Logged in:', response);
        // Navigate to dashboard
      },
      error: (err) => {
        console.error('Login failed:', err);
      }
    });
  }

  logout() {
    this.authService.logout();
    // Navigate to home
  }

  get isLoggedIn() {
    return this.authService.isAuthenticated();
  }
}
```

### 3. Protected API Calls

```typescript
// The ApiService automatically adds JWT token to headers
this.apiService.followArtisan(artisanId).subscribe({
  next: () => {
    console.log('Successfully followed artisan');
  },
  error: (err) => {
    if (err.status === 401) {
      // Redirect to login
    }
  }
});
```

---

## 🔐 Authentication

### Token Storage
- JWT token stored in `localStorage` with key `'token'`
- User data stored in `localStorage` with key `'user'`

### Token Usage
- Automatically added to all protected API calls
- Format: `Authorization: Bearer <token>`
- Expires after 7 days (configured in backend)

### Checking Authentication
```typescript
if (this.authService.isAuthenticated()) {
  // User is logged in
} else {
  // Redirect to login
}
```

---

## 🧪 Testing the Integration

### 1. Start Both Servers

**Backend**:
```bash
cd looma-backend
dotnet run
```
Access: http://localhost:5297

**Frontend**:
```bash
cd looma-frontend
npm start
```
Access: http://localhost:4200

### 2. Test API Connection

Open browser console and check:
- Home page should log: "Loaded products from API"
- Artisan profile should log: "Loaded artisan from API"

### 3. Test Endpoints

**Get Products**:
```
Open: http://localhost:4200
Check console for API calls
```

**Get Artisan**:
```
Open: http://localhost:4200/artisan/1
Check console for API calls
```

### 4. Test Authentication

**Register** (using Swagger):
```
POST http://localhost:5297/api/auth/register
{
  "email": "test@example.com",
  "password": "Password123!",
  "firstName": "Test",
  "lastName": "User",
  "isArtisan": false
}
```

**Login** (using Swagger):
```
POST http://localhost:5297/api/auth/login
{
  "email": "test@example.com",
  "password": "Password123!"
}
```

Copy the token and use it in Angular:
```typescript
localStorage.setItem('token', 'YOUR_TOKEN_HERE');
```

---

## 🔧 CORS Configuration

### Backend (Already Configured)
```csharp
// Program.cs
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

app.UseCors("AllowAngular");
```

### Frontend
- No additional CORS configuration needed
- HttpClient handles CORS automatically

---

## 📊 API Response Formats

### Success Response
```json
{
  "id": 1,
  "name": "Product Name",
  "price": 99.99,
  ...
}
```

### Error Response
```json
{
  "message": "Error description",
  "errors": [...]
}
```

### Authentication Response
```json
{
  "token": "eyJhbGciOiJIUzUxMiIsInR5cCI6IkpXVCJ9...",
  "email": "user@example.com",
  "userId": "abc123",
  "firstName": "John",
  "lastName": "Doe",
  "isArtisan": false,
  "expiresAt": "2026-02-28T..."
}
```

---

## 🐛 Troubleshooting

### Issue: CORS Error
**Solution**: Ensure backend is running and CORS is configured correctly

### Issue: 401 Unauthorized
**Solution**: Check if token is valid and not expired
```typescript
console.log('Token:', localStorage.getItem('token'));
```

### Issue: API Not Responding
**Solution**: 
1. Check if backend is running: http://localhost:5297/swagger
2. Check network tab in browser DevTools
3. Verify API URL in environment.ts

### Issue: Data Not Loading
**Solution**:
1. Check browser console for errors
2. Verify backend has data (use Swagger to test)
3. Check network tab for API responses

---

## 📈 Next Steps

### Immediate
1. ✅ API Service created
2. ✅ Auth Service created
3. ✅ Home component integrated
4. ✅ Artisan profile integrated
5. 🔲 Add seed data to backend
6. 🔲 Create login/register pages

### Short Term
7. 🔲 Integrate Product Detail page
8. 🔲 Integrate Browse Artisans page
9. 🔲 Implement Cart functionality
10. 🔲 Implement Checkout flow

### Long Term
11. 🔲 Add error interceptor
12. 🔲 Add loading interceptor
13. 🔲 Implement refresh token logic
14. 🔲 Add offline support

---

## 📚 Additional Resources

- **Backend API**: http://localhost:5297/swagger
- **Frontend**: http://localhost:4200
- **API Documentation**: See Swagger UI
- **Backend Code**: `looma-backend/`
- **Frontend Code**: `looma-frontend/`

---

## ✅ Integration Checklist

- [x] Environment configuration
- [x] ApiService created
- [x] AuthService created
- [x] HttpClient configured
- [x] Home component integrated
- [x] Artisan profile integrated
- [x] Error handling implemented
- [x] Loading states added
- [x] Authentication flow working
- [x] CORS configured
- [ ] Login/Register pages
- [ ] All pages integrated
- [ ] Error interceptor
- [ ] Loading interceptor

---

**Status**: ✅ Backend Integration Complete  
**Date**: February 21, 2026  
**Frontend**: Connected to API  
**Backend**: Running and accessible
