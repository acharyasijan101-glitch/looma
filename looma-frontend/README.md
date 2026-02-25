# Looma Frontend - Angular 18

Authentic products from remote regions, curated and connected to the world.

## Tech Stack

- **Angular 18** (Latest LTS)
- **TypeScript**
- **Tailwind CSS** (with custom Looma design system)
- **SCSS**
- **Standalone Components** (Modern Angular architecture)

## Design System

- Primary Color: `#cf5417` (Terracotta Orange)
- Font: Manrope
- Dark Mode: Supported
- Icons: Material Symbols Outlined

## Project Structure

```
looma-frontend/
├── src/
│   ├── app/
│   │   ├── pages/              # Page components (lazy loaded)
│   │   │   ├── home/
│   │   │   ├── product-detail/
│   │   │   ├── artisan-profile/
│   │   │   ├── browse-artisans/
│   │   │   ├── explore/
│   │   │   ├── cart/
│   │   │   ├── checkout/
│   │   │   └── journal/
│   │   ├── shared/
│   │   │   └── components/     # Reusable components
│   │   │       ├── header/
│   │   │       └── footer/
│   │   ├── app.component.ts
│   │   └── app.routes.ts       # Route configuration
│   ├── styles.scss             # Global styles + Tailwind
│   └── index.html
├── tailwind.config.js          # Tailwind configuration
├── angular.json
├── package.json
└── tsconfig.json
```

## Installation & Setup

### Prerequisites

- Node.js 18+ and npm
- Angular CLI (will be installed via npm)

### Step 1: Install Dependencies

```bash
cd looma-frontend
npm install
```

### Step 2: Install Tailwind Forms Plugin

```bash
npm install -D @tailwindcss/forms
```

### Step 3: Run Development Server

```bash
npm start
```

The application will be available at `http://localhost:4200`

## Available Scripts

- `npm start` - Start development server
- `npm run build` - Build for production
- `npm run watch` - Build in watch mode
- `npm test` - Run unit tests

## Features Implemented

### ✅ Completed
- Home page with hero section
- Curated collections grid
- Editorial stories section
- Interactive map preview
- Newsletter subscription
- Responsive header with search
- Footer with links
- Routing setup
- Dark mode support
- Tailwind CSS integration

### 🚧 To Be Implemented
- Product detail pages
- Artisan profile pages
- Browse/filter functionality
- Shopping cart
- Checkout flow
- Order confirmation
- My Looma Journal
- Authentication
- Backend API integration
- State management (NgRx/Signals)

## Key Pages

1. **Home** (`/`) - Gallery-first landing page with storytelling
2. **Product Detail** (`/product/:id`) - Immersive product showcase
3. **Artisan Profile** (`/artisan/:id`) - Artisan bio and works
4. **Browse Artisans** (`/artisans`) - Discover artisans
5. **Explore** (`/explore`) - Filter and browse products
6. **Cart** (`/cart`) - Shopping cart
7. **Checkout** (`/checkout`) - Checkout flow
8. **Journal** (`/journal`) - User's saved items

## Design Principles

- **Gallery-First**: Rich imagery and visual storytelling
- **Authenticity**: Verified products with GI tags and certificates
- **Storytelling**: Every product has a narrative
- **Ethical Commerce**: Transparent transactions
- **Responsive**: Mobile and desktop optimized

## Next Steps

1. Implement remaining page components
2. Create product and artisan data models
3. Set up state management
4. Integrate with backend API
5. Add authentication
6. Implement shopping cart functionality
7. Add payment integration
8. Optimize images and performance
9. Add animations and transitions
10. Implement search functionality

## Browser Support

- Chrome (latest)
- Firefox (latest)
- Safari (latest)
- Edge (latest)

## License

Proprietary - Looma Heritage © 2024
