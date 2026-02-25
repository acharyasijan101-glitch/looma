# Looma API Endpoints

## Backend Server
**Base URL:** http://localhost:5297

⚠️ **Important:** The root URL (http://localhost:5297/) returns 404 because this is an API-only backend. You must use the `/api/` endpoints below.

## Authentication Endpoints

### 1. Login
```
POST http://localhost:5297/api/auth/login
Content-Type: application/json

{
  "email": "admin@looma.com",
  "password": "Admin123!"
}
```

### 2. Register
```
POST http://localhost:5297/api/auth/register
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "Password123!",
  "firstName": "John",
  "lastName": "Doe",
  "isArtisan": false
}
```

### 3. Get Impersonatable Users (Admin Only)
```
GET http://localhost:5297/api/auth/impersonatable-users
Authorization: Bearer {your-admin-token}
```

### 4. Impersonate User (Admin Only)
```
POST http://localhost:5297/api/auth/impersonate/{userId}
Authorization: Bearer {your-admin-token}
```

### 5. Stop Impersonation
```
POST http://localhost:5297/api/auth/stop-impersonation
Authorization: Bearer {your-impersonation-token}
```

## Product Endpoints

### Get All Products
```
GET http://localhost:5297/api/products
```

### Get Product by ID
```
GET http://localhost:5297/api/products/{id}
```

### Get Featured Products
```
GET http://localhost:5297/api/products/featured
```

### Search Products
```
GET http://localhost:5297/api/search?query=wool&category=Textiles
```

## Artisan Endpoints

### Get All Artisans
```
GET http://localhost:5297/api/artisans
```

### Get Artisan by ID
```
GET http://localhost:5297/api/artisans/{id}
```

## Cart Endpoints

### Get Cart
```
GET http://localhost:5297/api/cart
Authorization: Bearer {your-token}
```

### Add to Cart
```
POST http://localhost:5297/api/cart/add
Authorization: Bearer {your-token}
Content-Type: application/json

{
  "productId": 1,
  "quantity": 2
}
```

## Order Endpoints

### Get My Orders
```
GET http://localhost:5297/api/orders
Authorization: Bearer {your-token}
```

### Create Order
```
POST http://localhost:5297/api/orders
Authorization: Bearer {your-token}
Content-Type: application/json

{
  "items": [
    {
      "productId": 1,
      "quantity": 2
    }
  ]
}
```

## Testing with Browser

You can test these endpoints using:

1. **Browser Extensions:**
   - Postman
   - Thunder Client (VS Code)
   - REST Client (VS Code)

2. **PowerShell (from terminal):**
```powershell
# Login
$body = @{email="admin@looma.com"; password="Admin123!"} | ConvertTo-Json
$response = Invoke-RestMethod -Uri "http://localhost:5297/api/auth/login" -Method POST -ContentType "application/json" -Body $body
$response

# Get Products
Invoke-RestMethod -Uri "http://localhost:5297/api/products" -Method GET
```

3. **Frontend (once fixed):**
   - The Angular frontend will be at: http://localhost:4201
   - It will communicate with the backend API automatically

## Swagger Documentation

The backend also has Swagger UI for testing:
```
http://localhost:5297/swagger
```

## Current Credentials

### Super Admin
- Email: admin@looma.com
- Password: Admin123!
- Can impersonate all users

### Producer Accounts
- maria.santos@looma.com | Password: Producer123!
- luca.valastro@looma.com | Password: Producer123!
- elena.vasquez@looma.com | Password: Producer123!
- raj.patel@looma.com | Password: Producer123!
- yuki.tanaka@looma.com | Password: Producer123!

## Quick Test

Try this in your browser:
```
http://localhost:5297/api/products
```

This should return a list of products in JSON format.
