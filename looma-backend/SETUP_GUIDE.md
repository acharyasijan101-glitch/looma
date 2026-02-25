# Looma Backend - Complete Setup Guide

## ✅ Installation Complete!

Your Looma .NET backend is fully set up and running!

## 🚀 Current Status

- ✅ .NET 8 Web API created
- ✅ All NuGet packages installed
- ✅ Database created (LoomaDb)
- ✅ Migrations applied
- ✅ Backend running on: **http://localhost:5297**
- ✅ Swagger UI available at: **http://localhost:5297/swagger**

## 📦 Installed Packages

- Microsoft.AspNetCore.Identity.EntityFrameworkCore 8.0.11
- Microsoft.EntityFrameworkCore.SqlServer 8.0.11
- Microsoft.EntityFrameworkCore.Tools 8.0.11
- Microsoft.EntityFrameworkCore.Design 8.0.11
- Microsoft.AspNetCore.Authentication.JwtBearer 8.0.11
- Swashbuckle.AspNetCore 10.1.4
- Stripe.net 50.3.0
- BCrypt.Net-Next 4.1.0

## 🗄️ Database Schema

### Tables Created:
- **AspNetUsers** - User accounts with Identity
- **Artisans** - Artisan profiles
- **ArtisanStats** - Artisan statistics
- **ArtisanWorks** - Artisan portfolio
- **ArtisanTechniques** - Artisan techniques
- **ArtisanCertifications** - Artisan certifications
- **ArtisanFollowers** - Follow system
- **Products** - Product catalog
- **ProductImages** - Product images
- **ProductMaterials** - Product materials
- **ProductDimensions** - Product dimensions
- **Orders** - Customer orders
- **OrderItems** - Order line items
- **CartItems** - Shopping cart
- **Wishlists** - User wishlists
- **Reviews** - Product reviews

## 🔌 API Endpoints

### Authentication
```
POST /api/auth/register - Register new user
POST /api/auth/login - Login user
GET /api/auth/validate - Validate JWT token
```

### Products
```
GET /api/products - Get all products
GET /api/products/{id} - Get product by ID
GET /api/products/featured - Get featured products
GET /api/products/category/{category} - Get by category
GET /api/products/artisan/{artisanId} - Get by artisan
POST /api/products - Create product (Auth required)
PUT /api/products/{id} - Update product (Auth required)
DELETE /api/products/{id} - Delete product (Auth required)
```

### Artisans
```
GET /api/artisans - Get all artisans
GET /api/artisans/{id} - Get artisan by ID
GET /api/artisans/{id}/products - Get artisan's products
POST /api/artisans/{id}/follow - Follow artisan (Auth required)
DELETE /api/artisans/{id}/follow - Unfollow artisan (Auth required)
GET /api/artisans/{id}/is-following - Check if following (Auth required)
```

## 🧪 Testing the API

### 1. Open Swagger UI
Navigate to: http://localhost:5297/swagger

### 2. Register a User
```json
POST /api/auth/register
{
  "email": "user@example.com",
  "password": "Password123!",
  "firstName": "John",
  "lastName": "Doe",
  "isArtisan": false
}
```

### 3. Login
```json
POST /api/auth/login
{
  "email": "user@example.com",
  "password": "Password123!"
}
```

Copy the `token` from the response.

### 4. Authorize in Swagger
Click the "Authorize" button in Swagger UI and enter:
```
Bearer YOUR_TOKEN_HERE
```

### 5. Test Protected Endpoints
Now you can test all authenticated endpoints!

## 🔧 Configuration

### Database Connection
Located in `appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=LoomaDb;Trusted_Connection=true;MultipleActiveResultSets=true"
}
```

### JWT Settings
```json
"JWT": {
  "Secret": "YourSuperSecretKeyForJWTTokenGenerationChangeThisInProduction123456789",
  "Issuer": "LoomaBackend",
  "Audience": "LoomaFrontend",
  "ExpiryInDays": 7
}
```

### CORS Settings
```json
"CORS": {
  "Origin": "http://localhost:4200"
}
```

## 🔄 Common Commands

### Run the Backend
```bash
cd looma-backend
dotnet run
```

### Create New Migration
```bash
dotnet ef migrations add MigrationName
```

### Update Database
```bash
dotnet ef database update
```

### Remove Last Migration
```bash
dotnet ef migrations remove
```

### Build Project
```bash
dotnet build
```

### Restore Packages
```bash
dotnet restore
```

## 📝 Next Steps

### 1. Add Seed Data
Create a `Data/DbSeeder.cs` file to populate initial data:
- Sample artisans
- Sample products
- Sample categories

### 2. Implement Additional Controllers
- CartController
- OrdersController
- ReviewsController
- WishlistController

### 3. Add File Upload
Implement image upload for:
- Product images
- Artisan profile images
- User avatars

### 4. Integrate Stripe
Configure Stripe for payment processing:
- Update Stripe keys in appsettings.json
- Implement payment endpoints

### 5. Add Email Service
Implement email notifications for:
- Order confirmations
- Password reset
- Welcome emails

### 6. Connect to Angular Frontend
Update Angular environment files:
```typescript
export const environment = {
  production: false,
  apiUrl: 'http://localhost:5297/api'
};
```

## 🔐 Security Notes

- JWT tokens expire after 7 days
- Passwords are hashed using Identity's default hasher
- HTTPS is enforced in production
- CORS is configured for Angular frontend
- SQL injection protection via EF Core

## 📚 Additional Resources

- [ASP.NET Core Documentation](https://docs.microsoft.com/aspnet/core)
- [Entity Framework Core](https://docs.microsoft.com/ef/core)
- [JWT Authentication](https://jwt.io)
- [Swagger/OpenAPI](https://swagger.io)

## 🐛 Troubleshooting

### Database Connection Issues
- Ensure SQL Server LocalDB is installed
- Check connection string in appsettings.json
- Run `dotnet ef database update`

### Port Already in Use
- Change port in `Properties/launchSettings.json`
- Or kill the process using the port

### CORS Errors
- Verify CORS origin matches Angular app URL
- Check CORS middleware order in Program.cs

## 📞 Support

For issues, please check:
1. Build output for errors
2. Database connection
3. Package versions compatibility

---

**Backend is ready for development!** 🎉

Access Swagger UI: http://localhost:5297/swagger
