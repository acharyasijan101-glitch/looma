# Looma Frontend - Navigation Map

## 🗺️ Complete Site Navigation Structure

```
┌─────────────────────────────────────────────────────────────────┐
│                         HEADER (All Pages)                       │
│  [Logo] Collections | Stories | Artisans | Origins  [🔍][🛒][👤] │
└─────────────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────────────┐
│                      HOME (/) ✅ COMPLETE                        │
├─────────────────────────────────────────────────────────────────┤
│  Hero Section                                                    │
│    → [Explore Collection] ──────────────→ /explore              │
│    → [Read the Story] (placeholder)                             │
│                                                                  │
│  Curated Collections                                            │
│    → [View All] ─────────────────────────→ /explore             │
│    → [Collection Card 1] ────────────────→ /product/1           │
│    → [Collection Card 2] ────────────────→ /product/2           │
│    → [Collection Card 3] ────────────────→ /product/3           │
│                                                                  │
│  Stories Section (placeholders)                                 │
│  Discovery Map (placeholder)                                    │
│  Newsletter (form not functional)                               │
└─────────────────────────────────────────────────────────────────┘
                              │
        ┌─────────────────────┼─────────────────────┐
        │                     │                     │
        ▼                     ▼                     ▼

┌──────────────────┐  ┌──────────────────┐  ┌──────────────────┐
│  EXPLORE         │  │  ARTISANS        │  │  PRODUCT DETAIL  │
│  /explore        │  │  /artisans       │  │  /product/:id    │
│  🟡 Placeholder  │  │  🟡 Placeholder  │  │  🟡 Placeholder  │
├──────────────────┤  ├──────────────────┤  ├──────────────────┤
│ Filter products  │  │ Browse artisans  │  │ Product info     │
│ by category      │  │ grid view        │  │ Images gallery   │
│                  │  │                  │  │ Artisan details  │
│ → /product/:id   │  │ → /artisan/:id   │  │ Add to cart      │
└──────────────────┘  └──────────────────┘  │                  │
                              │              │ → /cart          │
                              ▼              └──────────────────┘
                                                      │
                    ┌──────────────────┐              │
                    │ ARTISAN PROFILE  │              │
                    │ /artisan/:id     │              │
                    │ ✅ COMPLETE      │              │
                    ├──────────────────┤              │
                    │ Profile details  │              │
                    │ Stats & bio      │              │
                    │ Follow button    │              │
                    │ View products    │              │
                    │                  │              │
                    │ → /product/:id   │              │
                    └──────────────────┘              │
                                                      │
                                                      ▼
                                            ┌──────────────────┐
                                            │ SHOPPING CART    │
                                            │ /cart            │
                                            │ 🟡 Placeholder   │
                                            ├──────────────────┤
                                            │ Cart items list  │
                                            │ Quantity control │
                                            │ Remove items     │
                                            │ Order summary    │
                                            │                  │
                                            │ → /checkout      │
                                            └──────────────────┘
                                                      │
                                                      ▼
                                            ┌──────────────────┐
                                            │ CHECKOUT         │
                                            │ /checkout        │
                                            │ 🟡 Placeholder   │
                                            ├──────────────────┤
                                            │ Shipping info    │
                                            │ Payment details  │
                                            │ Order review     │
                                            │                  │
                                            │ → /order-conf... │
                                            └──────────────────┘
                                                      │
                                                      ▼
                                            ┌──────────────────┐
                                            │ ORDER            │
                                            │ CONFIRMATION     │
                                            │ /order-confirm...│
                                            │ ✅ COMPLETE      │
                                            ├──────────────────┤
                                            │ Success message  │
                                            │ Order number     │
                                            │ Delivery date    │
                                            │ Impact message   │
                                            │                  │
                                            │ → /journal       │
                                            │ → / (home)       │
                                            └──────────────────┘
                                                      │
                                                      ▼
                                            ┌──────────────────┐
                                            │ MY LOOMA JOURNAL │
                                            │ /journal         │
                                            │ 🟡 Placeholder   │
                                            ├──────────────────┤
                                            │ User dashboard   │
                                            │ Order tracking   │
                                            │ Followed artisans│
                                            │ Saved stories    │
                                            └──────────────────┘

┌─────────────────────────────────────────────────────────────────┐
│                       FOOTER (All Pages)                         │
│  About | Artisans | Stories | Contact                           │
│  Collections | New Arrivals | Gift Cards                        │
│  FAQ | Shipping | Returns                                       │
│  [Instagram] [Facebook] [Pinterest]                             │
└─────────────────────────────────────────────────────────────────┘
```

---

## 📱 User Journeys

### Journey 1: First-Time Visitor → Purchase
```
1. Land on Home (/)
2. Browse Collections → Click card → Product Detail (/product/:id)
3. Add to Cart → Shopping Cart (/cart)
4. Proceed to Checkout (/checkout)
5. Complete Purchase → Order Confirmation (/order-confirmation)
6. Track Order → My Journal (/journal)
```

### Journey 2: Discover Artisan → Follow → Purchase
```
1. Home (/)
2. Click "Artisans" in header → Browse Artisans (/artisans)
3. Click artisan card → Artisan Profile (/artisan/:id)
4. Click "Follow" button
5. Click "View Products" → Product Detail (/product/:id)
6. Add to Cart → Continue to purchase
```

### Journey 3: Explore by Category
```
1. Home (/)
2. Click "Collections" in header → Explore (/explore)
3. Filter by category
4. Click product → Product Detail (/product/:id)
5. View artisan → Artisan Profile (/artisan/:id)
```

### Journey 4: Returning User
```
1. Home (/)
2. Click profile icon → Login (not implemented yet)
3. My Journal (/journal)
4. View order status
5. Browse followed artisans
```

---

## 🔗 Link Matrix

### From Home Page

| Element | Destination | Status |
|---------|-------------|--------|
| Logo | `/` | ✅ |
| Collections (header) | `/explore` | ✅ |
| Artisans (header) | `/artisans` | ✅ |
| Cart icon | `/cart` | ✅ |
| Explore Collection btn | `/explore` | ✅ |
| Collection cards | `/product/:id` | ✅ |
| View All link | `/explore` | ✅ |

### From Artisan Profile

| Element | Destination | Status |
|---------|-------------|--------|
| Back button | Previous page | ✅ |
| View Products btn | Product list | 🟡 |
| Follow button | Toggle follow | 🟡 |

### From Product Detail

| Element | Destination | Status |
|---------|-------------|--------|
| Artisan name | `/artisan/:id` | 🟡 |
| Add to Cart btn | `/cart` | 🟡 |
| Related products | `/product/:id` | 🟡 |

### From Shopping Cart

| Element | Destination | Status |
|---------|-------------|--------|
| Continue Shopping | `/` | 🟡 |
| Checkout btn | `/checkout` | 🟡 |
| Product links | `/product/:id` | 🟡 |

### From Checkout

| Element | Destination | Status |
|---------|-------------|--------|
| Back to Cart | `/cart` | 🟡 |
| Complete Purchase | `/order-confirmation` | 🟡 |

### From Order Confirmation

| Element | Destination | Status |
|---------|-------------|--------|
| Track Order btn | `/journal` | ✅ |
| Continue Shopping | `/` | ✅ |

---

## 🎨 Page Status Legend

- ✅ **Complete**: Fully implemented with design and functionality
- 🟡 **Placeholder**: Route works, minimal content
- ⚠️ **Not Linked**: Link exists but goes nowhere
- ❌ **Missing**: Not implemented

---

## 📊 Implementation Progress

### Completed (3/9 pages)
1. ✅ Home Discovery
2. ✅ Artisan Profile
3. ✅ Order Confirmation

### In Progress (0/9 pages)
- None currently

### Pending (6/9 pages)
1. 🟡 Product Detail
2. 🟡 Browse Artisans
3. 🟡 Explore & Filter
4. 🟡 Shopping Cart
5. 🟡 Checkout
6. 🟡 My Looma Journal

---

## 🚀 Next Implementation Priority

### Phase 1: Core E-commerce (High Priority)
1. **Product Detail Page** - Show product info, images, add to cart
2. **Browse Artisans Page** - Grid of artisan cards
3. **Shopping Cart** - Cart management, quantity updates

### Phase 2: Purchase Flow (High Priority)
4. **Checkout Page** - Shipping, payment, order review
5. **Explore & Filter** - Product filtering and search

### Phase 3: User Features (Medium Priority)
6. **My Looma Journal** - Order tracking, followed artisans
7. **Authentication** - Login, register, profile

### Phase 4: Content Pages (Low Priority)
8. **Story Detail Pages** - Editorial content
9. **Static Pages** - About, Contact, FAQ

---

## 🔧 Technical Notes

### Routing Configuration
- All routes use lazy loading for performance
- Dynamic routes for products (`:id`) and artisans (`:id`)
- Wildcard route (`**`) redirects to home for 404 handling

### Navigation Components
- **Header**: Fixed position, visible on all pages
- **Footer**: Standard footer, visible on all pages
- **RouterLink**: Used for internal navigation
- **Back Navigation**: Uses `window.history.back()`

### Data Flow
- **DataService**: Provides mockup data for products and artisans
- **Route Params**: Used to fetch specific items by ID
- **State Management**: Currently none (to be added)

---

**Last Updated**: February 21, 2026  
**Status**: All routes functional, 3/9 pages complete
