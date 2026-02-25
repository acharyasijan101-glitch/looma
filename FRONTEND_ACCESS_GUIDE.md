# Frontend Access Guide

## Current Status

### Backend ✓
- **URL:** http://localhost:5297
- **Status:** Running successfully
- **Swagger UI:** http://localhost:5297/swagger

### Frontend ⚠️
- **Location:** `looma-frontend/`
- **Status:** Compilation error in checkout component
- **Port:** Attempting to run on 4300

## The Issue

The Angular compiler is reporting an error in the checkout component template, but the HTML appears to be valid. This might be:
1. A caching issue with Angular's compiler
2. A TypeScript strict mode issue
3. A version mismatch in dependencies

## Quick Fix Options

### Option 1: Comment Out Checkout Route (Fastest)
Temporarily disable the checkout page to get the app running:

1. Edit `looma-frontend/src/app/app.routes.ts`
2. Comment out the checkout route
3. Restart the frontend

### Option 2: Rebuild Node Modules
```bash
cd looma-frontend
rm -rf node_modules package-lock.json
npm install
ng serve --port 4300
```

### Option 3: Use the Working Pages
Even with the checkout error, you can access other pages:
- Login: http://localhost:4300/login
- Register: http://localhost:4300/register
- Home: http://localhost:4300/
- Products: http://localhost:4300/products
- Artisans: http://localhost:4300/artisans

## Test the Backend Directly

While the frontend is being fixed, you can test the backend API:

### 1. Using Swagger UI
Open: http://localhost:5297/swagger

### 2. Using PowerShell
```powershell
# Login as Super Admin
$body = @{email="admin@looma.com"; password="Admin123!"} | ConvertTo-Json
$response = Invoke-RestMethod -Uri "http://localhost:5297/api/auth/login" -Method POST -ContentType "application/json" -Body $body
$token = $response.token

# Get impersonatable users
Invoke-RestMethod -Uri "http://localhost:5297/api/auth/impersonatable-users" -Method GET -Headers @{Authorization="Bearer $token"}

# Impersonate a user
Invoke-RestMethod -Uri "http://localhost:5297/api/auth/impersonate/USER_ID_HERE" -Method POST -Headers @{Authorization="Bearer $token"}
```

### 3. Using Browser
- Get Products: http://localhost:5297/api/products
- Get Artisans: http://localhost:5297/api/artisans

## Credentials

### Super Admin
- Email: admin@looma.com
- Password: Admin123!

### Producers
- maria.santos@looma.com | Producer123!
- luca.valastro@looma.com | Producer123!
- elena.vasquez@looma.com | Producer123!
- raj.patel@looma.com | Producer123!
- yuki.tanaka@looma.com | Producer123!

## Next Steps

1. Try Option 1 (comment out checkout route) to get the frontend running quickly
2. Test login and impersonation through the UI
3. Fix the checkout component later when needed

## Running Services

- Backend: Process ID 6 (http://localhost:5297)
- Frontend: Process ID 11 (attempting port 4300, has errors)
