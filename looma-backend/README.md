# Looma Backend API

Complete .NET 8 Web API for Looma E-commerce Platform - Authentic artisan products marketplace.

## Features

- ✅ JWT Authentication & Authorization
- ✅ User Management (Customers & Artisans)
- ✅ Product Management
- ✅ Shopping Cart & Wishlist
- ✅ Order Management
- ✅ Reviews & Ratings
- ✅ Artisan Profiles & Following
- ✅ SQL Server Database with Entity Framework Core
- ✅ Swagger API Documentation
- ✅ CORS enabled for Angular frontend

## Tech Stack

- .NET 8.0
- ASP.NET Core Web API
- Entity Framework Core 8.0
- SQL Server (LocalDB)
- Identity Framework for Authentication
- JWT Bearer Tokens
- Swagger/OpenAPI

## Prerequisites

- .NET 8 SDK
- SQL Server or SQL Server LocalDB
- Visual Studio 2022 or VS Code

## Installation

### 1. Install Dependencies

All packages are already configured in the project:

```bash
cd looma-backend
dotnet restore
```

### 2. Configure Database

Update `appsettings.json` with your SQL Server connection string:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=LoomaDb;Trusted_Connection=true;MultipleActiveResultSets=true"
}
```

### 3. Run Database Migrations

```bash
# Create initial migration
dotnet ef migrations add InitialCreate

# Update database
dotnet ef database update
```

### 4. Run the Application

```bash
dotnet run
```

The API will be available at:
- HTTPS: `https://localhost:7000`
- HTTP: `http://localhost:5000`
- Swagger UI: `https://localhost:7000/swagger`

## API Endpoints

### Authentication

- `POST /api/auth/register` - Register new user
- `POST /api/auth/login` - Login user
- `GET /api/auth/validate` - Validate JWT token

### Products

- `GET /api/products` - Get all products
- `GET /api/products/{id}` - Get product by ID
- `GET /api/products/featured` - Get featured products
- `GET /api/products/category/{category}` - Get products by category
- `POST /api/products` - Create product (Artisan only)
- `PUT /api/products/{id}` - Update product (Artisan only)
- `DELETE /api/products/{id}` - Delete product (Artisan only)

### Artisans

- `GET /api/artisans` - Get all artisans
- `GET /api/artisans/{id}` - Get artisan by ID
- `GET /api/artisans/{id}/products` - Get artisan's products
- `POST /api/artisans/{id}/follow` - Follow artisan
- `DELETE /api/artisans/{id}/follow` - Unfollow artisan

### Cart

- `GET /api/cart` - Get user's cart
- `POST /api/cart` - Add item to cart
- `PUT /api/cart/{id}` - Update cart item quantity
- `DELETE /api/cart/{id}` - Remove item from cart
- `DELETE /api/cart/clear` - Clear cart

### Orders

- `GET /api/orders` - Get user's orders
- `GET /api/orders/{id}` - Get order by ID
- `POST /api/orders` - Create order
- `PUT /api/orders/{id}/status` - Update order status (Admin/Artisan)

### Reviews

- `GET /api/products/{id}/reviews` - Get product reviews
- `POST /api/reviews` - Create review
- `PUT /api/reviews/{id}` - Update review
- `DELETE /api/reviews/{id}` - Delete review

### Wishlist

- `GET /api/wishlist` - Get user's wishlist
- `POST /api/wishlist` - Add to wishlist
- `DELETE /api/wishlist/{id}` - Remove from wishlist

## Database Schema

### Core Tables

- **Users** - User accounts (Identity)
- **Artisans** - Artisan profiles
- **Products** - Product catalog
- **Orders** - Customer orders
- **OrderItems** - Order line items
- **CartItems** - Shopping cart
- **Wishlists** - User wishlists
- **Reviews** - Product reviews
- **ArtisanFollowers** - Artisan following system

## Configuration

### JWT Settings

Update in `appsettings.json`:

```json
"JWT": {
  "Secret": "YourSecretKey",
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

## Development

### Add New Migration

```bash
dotnet ef migrations add MigrationName
dotnet ef database update
```

### Remove Last Migration

```bash
dotnet ef migrations remove
```

### Seed Database

Run the application - seed data will be automatically created on first run.

## Security

- Passwords are hashed using Identity's default hasher
- JWT tokens expire after 7 days
- HTTPS enforced in production
- CORS configured for specific origins
- SQL injection protection via EF Core parameterized queries

## Testing

Use Swagger UI at `https://localhost:7000/swagger` to test all endpoints.

### Sample Login

```json
{
  "email": "user@example.com",
  "password": "Password123"
}
```

## Deployment

### Publish for Production

```bash
dotnet publish -c Release -o ./publish
```

### Environment Variables

Set these in production:

- `ConnectionStrings__DefaultConnection`
- `JWT__Secret`
- `CORS__Origin`
- `Stripe__SecretKey`

## License

MIT License - Looma E-commerce Platform

## Support

For issues and questions, please create an issue in the repository.
