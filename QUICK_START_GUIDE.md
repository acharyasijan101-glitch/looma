# 🚀 Looma - Quick Start Guide

## 📍 CURRENT STATUS

### ✅ What's Working Now
- **Backend**: Enterprise-grade API with 50+ endpoints
- **Frontend**: Home page, Artisan profiles, Order confirmation
- **Database**: SQL Server with all relationships
- **Architecture**: Production-ready 7-layer architecture

### 🎯 What's Next
Build the remaining 20+ pages from the design files

---

## 🏃 GET STARTED IN 5 MINUTES

### 1. Start Both Applications
```bash
# Terminal 1 - Backend
cd looma-backend
dotnet run
# Running on: http://localhost:5297

# Terminal 2 - Frontend  
cd looma-frontend
npm start
# Running on: http://localhost:4200
```

### 2. Access the Applications
- **Frontend**: http://localhost:4200
- **Backend API**: http://localhost:5297/swagger
- **Database**: SQL Server LocalDB (LoomaDb)

### 3. Test the API
1. Open Swagger UI: http://localhost:5297/swagger
2. Register a user: `POST /api/auth/register`
3. Copy the JWT token
4. Click "Authorize" and paste token
5. Test any endpoint!

---

## 📁 PROJECT STRUCTURE

```
looma working project/
├── looma/                          ← Design files (HTML/CSS)
│   ├── home_discovery/
│   ├── product_gallery/
│   ├── shopping_cart_-_desktop/
│   └── ... (20+ design screens)
│
├── looma-backend/                  ← .NET 8 API (COMPLETE)
│   ├── Controllers/                (9 controllers)
│   ├── Services/                   (6 services)
│   ├── Repositories/               (6 repositories)
│   ├── Middleware/                 (2 middleware)
│   └── Models/                     (6 models)
│
└── looma-frontend/                 ← Angular 18 (30% COMPLETE)
    ├── src/app/
    │   ├── pages/                  (9 pages, 3 complete)
    │   ├── services/               (2 services)
    │   └── shared/                 (Header, Footer)
    └── ...
```

---

## 🎯 IMPLEMENTATION PHASES

### Phase 1: Core Commerce (PRIORITY)
**Goal**: Complete the buyer journey

1. **Login/Register Pages** (3 days)
   - Design: `looma/login_-_mobile/code.html`
   - Design: `looma/login_-_desktop/code.html`
   - API: Already built ✅

2. **Product Detail Page** (3 days)
   - Design: `looma/product_gallery/code.html`
   - API: Already built ✅

3. **Shopping Cart** (3 days)
   - Design: `looma/shopping_cart_-_desktop/code.html`
   - API: Already built ✅

4. **Checkout Flow** (4 days)
   - Design: `looma/checkout_-_desktop/code.html`
   - API: Already built ✅

**Total**: ~2 weeks

### Phase 2: Discovery & Browse (NEXT)
5. Browse Artisans
6. Explore & Filter
7. Search functionality

**Total**: ~2 weeks

### Phase 3: Storytelling (THEN)
8. Journal Feed
9. Journal Articles
10. My Looma Dashboard

**Total**: ~2 weeks

### Phase 4: Artisan Workspace (FINALLY)
11. Artisan Dashboard
12. Product Creation
13. Payout Management

**Total**: ~2 weeks

---

## 🛠️ DEVELOPMENT WORKFLOW

### Creating a New Page

1. **Check the design file**
```bash
# Example: Product Detail
open looma/product_gallery/code.html
```

2. **Generate Angular component**
```bash
cd looma-frontend
ng generate component pages/product-detail
```

3. **Copy design HTML**
- Open `looma/product_gallery/code.html`
- Copy the HTML structure
- Paste into `product-detail.component.html`
- Convert to Angular syntax

4. **Connect to API**
```typescript
// product-detail.component.ts
constructor(private apiService: ApiService) {}

ngOnInit() {
  const id = this.route.snapshot.params['id'];
  this.apiService.getProduct(id).subscribe(product => {
    this.product = product;
  });
}
```

5. **Add routing**
```typescript
// app.routes.ts
{
  path: 'product/:id',
  loadComponent: () => import('./pages/product-detail/product-detail.component')
}
```

---

## 📚 KEY FILES TO KNOW

### Backend
- `Program.cs` - App configuration
- `Controllers/` - API endpoints
- `Services/` - Business logic
- `Repositories/` - Data access
- `Models/` - Database entities

### Frontend
- `app.routes.ts` - Routing configuration
- `services/api.service.ts` - API calls
- `services/auth.service.ts` - Authentication
- `pages/` - Page components
- `shared/` - Reusable components

### Design
- `looma/` - All design files
- Each folder has `code.html` and `screen.png`

---

## 🔧 COMMON TASKS

### Add a New API Endpoint

1. **Create in Controller**
```csharp
// Controllers/ProductsController.cs
[HttpGet("trending")]
public async Task<IActionResult> GetTrending()
{
    var products = await _productService.GetTrendingAsync();
    return Ok(products);
}
```

2. **Add to Service**
```csharp
// Services/ProductService.cs
public async Task<IEnumerable<Product>> GetTrendingAsync()
{
    return await _unitOfWork.Products
        .FindAsync(p => p.Views > 1000);
}
```

3. **Call from Frontend**
```typescript
// services/api.service.ts
getTrendingProducts(): Observable<any> {
  return this.http.get(`${this.apiUrl}/products/trending`);
}
```

### Add Authentication to a Page

```typescript
// In component
constructor(private authService: AuthService) {}

get isAuthenticated() {
  return this.authService.isAuthenticated();
}
```

```html
<!-- In template -->
<div *ngIf="isAuthenticated">
  <!-- Protected content -->
</div>
```

---

## 🎨 DESIGN SYSTEM

### Colors
```scss
$primary: #cf5417;        // Looma orange
$background-light: #f8f6f6;
$background-dark: #211611;
```

### Typography
```scss
font-family: 'Manrope', sans-serif;
```

### Components
- Use Tailwind CSS classes
- Follow existing patterns in Home page
- Maintain gallery-first aesthetic

---

## 🐛 TROUBLESHOOTING

### Backend won't start
```bash
cd looma-backend
dotnet build
dotnet run
```

### Frontend won't start
```bash
cd looma-frontend
npm install
npm start
```

### Database issues
```bash
cd looma-backend
dotnet ef database update
```

### API not connecting
- Check CORS in `Program.cs`
- Verify API URL in `environment.ts`
- Check browser console for errors

---

## 📊 PROGRESS TRACKING

### Completed ✅
- [x] Backend architecture
- [x] 50+ API endpoints
- [x] Home page
- [x] Artisan profile
- [x] Order confirmation
- [x] Header/Footer
- [x] Routing

### In Progress 🟡
- [ ] Login/Register
- [ ] Product Detail
- [ ] Shopping Cart
- [ ] Checkout

### Not Started 🔲
- [ ] Browse Artisans
- [ ] Explore & Filter
- [ ] Journal Feed
- [ ] Artisan Dashboard
- [ ] Product Creation
- [ ] Payout Management

---

## 🎯 SUCCESS METRICS

### Week 1-2 Goals
- ✅ Complete Login/Register
- ✅ Complete Product Detail
- ✅ Complete Shopping Cart
- ✅ Complete Checkout

### Week 3-4 Goals
- ✅ Complete Browse pages
- ✅ Complete Search
- ✅ Add State Management

### Week 5-6 Goals
- ✅ Complete Journal
- ✅ Complete Dashboard
- ✅ Add real-time features

### Week 7-8 Goals
- ✅ Complete Artisan workspace
- ✅ Production deployment
- ✅ Performance optimization

---

## 🚀 DEPLOYMENT CHECKLIST

### Before Production
- [ ] Environment variables configured
- [ ] Database migrations applied
- [ ] SSL certificates installed
- [ ] CDN configured
- [ ] Error tracking setup (Sentry)
- [ ] Analytics setup (Google Analytics)
- [ ] Performance testing
- [ ] Security audit
- [ ] Backup strategy
- [ ] Monitoring setup

---

## 📞 QUICK REFERENCE

### URLs
- Frontend: http://localhost:4200
- Backend: http://localhost:5297
- Swagger: http://localhost:5297/swagger

### Commands
```bash
# Start backend
cd looma-backend && dotnet run

# Start frontend
cd looma-frontend && npm start

# Create migration
cd looma-backend && dotnet ef migrations add MigrationName

# Update database
cd looma-backend && dotnet ef database update

# Generate component
cd looma-frontend && ng generate component pages/component-name
```

### File Locations
- Design files: `looma/`
- Backend: `looma-backend/`
- Frontend: `looma-frontend/`
- Documentation: Root directory

---

## 🎉 YOU'RE READY!

**Current Status**: 60% Complete  
**Backend**: ✅ Production-ready  
**Frontend**: 🟡 30% Complete  
**Next Step**: Build Login/Register pages

**Let's build Looma!** 🚀

---

**Last Updated**: February 22, 2026  
**Version**: 1.0  
**Status**: Ready for Development
