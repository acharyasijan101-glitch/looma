# 👥 Producer/Artisan Accounts

## Overview
I've created 5 producer/artisan accounts with complete profiles, products, and sample data.

---

## 🔐 Login Credentials

### 1. Maria Santos (Andean Textiles)
- **Email**: `maria.santos@looma.com`
- **Password**: `Producer123!`
- **Location**: Cusco, Peru
- **Specialty**: Andean Textiles
- **Experience**: 30 years
- **Products**: Alpaca Wool Throw

### 2. Luca Valastro (Italian Pottery)
- **Email**: `luca.valastro@looma.com`
- **Password**: `Producer123!`
- **Location**: Calabria, Italy
- **Specialty**: Terracotta Pottery
- **Experience**: 25 years
- **Products**: Terracotta Clay Vase

### 3. Elena Vasquez (Peruvian Weaving)
- **Email**: `elena.vasquez@looma.com`
- **Password**: `Producer123!`
- **Location**: Ayacucho, Peru
- **Specialty**: Backstrap Loom Weaving
- **Experience**: 40 years
- **Products**: Indigo Khadi Throw

### 4. Raj Patel (Indian Metalwork)
- **Email**: `raj.patel@looma.com`
- **Password**: `Producer123!`
- **Location**: Jaipur, Rajasthan, India
- **Specialty**: Metal Craftsmanship
- **Experience**: 20 years
- **Products**: Brass Tiffin Box

### 5. Yuki Tanaka (Japanese Woodwork)
- **Email**: `yuki.tanaka@looma.com`
- **Password**: `Producer123!`
- **Location**: Kyoto, Japan
- **Specialty**: Japanese Woodwork
- **Experience**: 35 years
- **Products**: Japanese Wooden Bowl

---

## 📊 What's Included

Each artisan profile includes:

### Profile Information
- ✅ Full name and bio
- ✅ Location and specialty
- ✅ Years of experience
- ✅ Profile and cover images
- ✅ User account with "Producer" role

### Statistics
- ✅ Total sales
- ✅ Products sold
- ✅ Average rating
- ✅ Total reviews

### Portfolio
- ✅ Work samples with images
- ✅ Techniques and descriptions
- ✅ Certifications and awards

### Products
- ✅ At least 1 product per artisan
- ✅ Product images
- ✅ Materials and dimensions
- ✅ Pricing and stock quantity
- ✅ Some marked as "Featured"

---

## 🚀 How to Seed the Database

### Option 1: Automatic (Recommended)
The database will be seeded automatically when you run the backend:

```bash
cd looma-backend
dotnet run
```

The seed data will only be added if the database is empty (no existing artisans).

### Option 2: Using PowerShell Script
```powershell
cd looma-backend
.\seed-database.ps1
```

### Option 3: Manual Seeding
If you need to re-seed:
1. Delete the database or clear the Artisans table
2. Run the application
3. The seed data will be automatically added

---

## 🔍 Verify Seeding

### Check in Swagger UI
1. Navigate to `http://localhost:5297/swagger`
2. Try `GET /api/artisans` - Should return 5 artisans
3. Try `GET /api/products` - Should return 5 products

### Check in Frontend
1. Navigate to `http://localhost:4200`
2. Go to Browse Artisans page
3. You should see all 5 artisan profiles

### Login Test
1. Go to `http://localhost:4200/login`
2. Use any of the producer emails above
3. Password: `Producer123!`
4. You should be logged in successfully

---

## 📝 Sample Data Details

### Products Created
1. **Andean Alpaca Wool Throw** - $185.00 (Featured)
2. **Terracotta Clay Vase** - $420.00 (Featured)
3. **Indigo Khadi Throw** - $120.00 (Featured)
4. **Brass Tiffin Box** - $60.00
5. **Japanese Wooden Bowl** - $95.00 (Featured)

### Artisan Stats
- Total Sales: 750 - 1,500
- Products Sold: 280 - 520
- Average Rating: 4.7 - 5.0
- Total Reviews: 150 - 310

---

## 🎯 Use Cases

### For Testing
- Login as a producer to test producer features
- View artisan profiles from buyer perspective
- Test product browsing and filtering
- Test cart and checkout with real products

### For Development
- Use as reference data for new features
- Test API endpoints with real data
- Develop artisan dashboard features
- Test product management features

### For Demo
- Show complete artisan profiles
- Demonstrate product catalog
- Show authentic artisan stories
- Display certifications and techniques

---

## 🔧 Technical Details

### Database Tables Populated
- ✅ `AspNetUsers` - 5 producer accounts
- ✅ `Artisans` - 5 artisan profiles
- ✅ `ArtisanStats` - Statistics for each artisan
- ✅ `ArtisanWorks` - Portfolio items
- ✅ `ArtisanTechniques` - Craft techniques
- ✅ `ArtisanCertifications` - Awards and certifications
- ✅ `Products` - 5 sample products
- ✅ `ProductImages` - Product photos
- ✅ `ProductMaterials` - Material composition
- ✅ `ProductDimensions` - Size specifications

### Seed Data Location
- **File**: `looma-backend/Data/SeedData.cs`
- **Called from**: `Program.cs` on application startup
- **Condition**: Only seeds if database is empty

---

## 🎨 Customization

To add more producers or modify existing ones, edit:
```
looma-backend/Data/SeedData.cs
```

Then restart the application or clear the database to re-seed.

---

## ✅ Quick Test

After seeding, test with this curl command:

```bash
# Get all artisans
curl http://localhost:5297/api/artisans

# Login as producer
curl -X POST http://localhost:5297/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"maria.santos@looma.com","password":"Producer123!"}'
```

---

## 📞 Support

If seeding fails:
1. Check database connection in `appsettings.json`
2. Ensure migrations are applied: `dotnet ef database update`
3. Check console output for error messages
4. Verify SQL Server is running

---

**Status**: ✅ Ready to Use  
**Accounts**: 5 Producer Accounts  
**Products**: 5 Sample Products  
**Password**: `Producer123!` (all accounts)
