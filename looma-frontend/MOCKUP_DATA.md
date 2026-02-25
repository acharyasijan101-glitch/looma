# Looma Frontend - Mockup Data Documentation

## ✅ Mockup Data System Created

I've implemented a centralized data service with realistic mockup data for all pages.

### 📁 Files Created:

1. **`src/app/shared/models/product.model.ts`**
   - TypeScript interfaces for all data types
   - Product, Artisan, CartItem, Order, Story models

2. **`src/app/shared/services/data.service.ts`**
   - Injectable service with mockup data
   - Methods to retrieve products, artisans, stories

### 📊 Mockup Data Included:

#### Products (6 items)
1. **Terracotta Vase** - $85.00
   - Category: Ceramics
   - Artisan: Mateo Ceramics (Tuscany, Italy)
   - Materials: Organic Clay, Natural Glaze
   - Dimensions: 25cm x 15cm, 1.2kg

2. **Indigo Khadi Throw** - $120.00
   - Category: Textiles
   - Artisan: Elena Rodriguez (Oaxaca, Mexico)
   - Materials: Hand-spun Cotton, Natural Indigo
   - Dimensions: 180cm x 120cm, 0.8kg

3. **Hand-woven Rattan Tray** - $45.00
   - Category: Home Decor
   - Artisan: Amara Crafts (Bali, Indonesia)
   - Materials: Sustainable Rattan

4. **Brass Tiffin Box** - $60.00
   - Category: Metalware
   - Artisan: Maharashtra Metals (Pune, India)
   - Materials: Polished Brass

5. **Teak Carved Bowl** - $55.00
   - Category: Woodwork
   - Artisan: Kerala Woodworkers (Kochi, India)
   - Materials: Teak Wood, Natural Oil

6. **Kashmiri Wool Rug** - $240.00
   - Category: Textiles
   - Artisan: Srinagar Weaves (Kashmir, India)
   - Materials: Pure Wool, Natural Dyes

#### Artisans (2 profiles)
1. **Elena Rodriguez** - Master Weaver
   - Location: Oaxaca, Mexico
   - Speciality: Zapotec weaving traditions
   - Stats: 3 Generations, 15+ Families, 100% Organic
   - Products: 24 items
   - Followers: 1,250

2. **Mateo Valastro** - Master Potter
   - Location: Tuscany, Italy
   - Speciality: Terracotta pottery
   - Stats: 6 Generations, 1200°C Kiln, 100% Natural
   - Products: 18 items
   - Followers: 890

#### Stories (3 articles)
1. **Preserving the 1,000-Year-Old Stitch**
   - Category: Tradition
   - Read Time: 5 min

2. **Rhythms of the Loom: Sound of Craft**
   - Category: Process
   - Read Time: 8 min

3. **Sustainable Dyeing: The Color of Rain**
   - Category: Materials
   - Read Time: 4 min

### 🔧 Service Methods:

```typescript
// Get all products
getProducts(): Product[]

// Get single product by ID
getProduct(id: number): Product | undefined

// Get all artisans
getArtisans(): Artisan[]

// Get single artisan by ID
getArtisan(id: number): Artisan | undefined

// Get all stories
getStories(): Story[]

// Get featured products only
getFeaturedProducts(): Product[]

// Get products by category
getProductsByCategory(category: string): Product[]

// Get products by artisan
getProductsByArtisan(artisanId: number): Product[]
```

### 📝 Data Models:

#### Product Interface
```typescript
{
  id: number;
  name: string;
  description: string;
  price: number;
  images: string[];
  category: string;
  artisan: { id, name, location };
  region: string;
  materials: string[];
  dimensions?: { height, width, depth, weight };
  inStock: boolean;
  featured: boolean;
}
```

#### Artisan Interface
```typescript
{
  id: number;
  name: string;
  title: string;
  location: string;
  country: string;
  heroImage: string;
  profileImage: string;
  bio: string;
  description: string;
  quote: string;
  stats: Array<{ icon, value, label }>;
  works: Array<{ image, aspect }>;
  techniques: Array<{ title, description, image }>;
  certifications: Array<{ icon, title, org }>;
  productsCount: number;
  followersCount: number;
}
```

### 🎯 Usage Example:

```typescript
import { DataService } from './shared/services/data.service';

export class MyComponent {
  constructor(private dataService: DataService) {}

  ngOnInit() {
    // Get all products
    const products = this.dataService.getProducts();
    
    // Get specific product
    const product = this.dataService.getProduct(1);
    
    // Get artisan
    const artisan = this.dataService.getArtisan(1);
    
    // Get featured products
    const featured = this.dataService.getFeaturedProducts();
  }
}
```

### ✅ Integration Status:

- ✅ Models created
- ✅ Data service created with mockup data
- ✅ Home component updated to use service
- 🔧 Ready to integrate with other pages

### 📦 Next Steps:

1. Update Browse Artisans page to use `getProducts()`
2. Update Product Detail page to use `getProduct(id)`
3. Update Artisan Profile page to use `getArtisan(id)`
4. Update Explore page to use `getProductsByCategory()`
5. Create Cart service to manage shopping cart state
6. Add more mockup data as needed

### 🌐 All Images Included:

All mockup data uses real images from your design files, ensuring visual consistency across the application.

---

**Status**: ✅ Mockup data system fully implemented and ready to use!
