# Looma Frontend - Quick Start Guide

## 🚀 Get Started in 3 Steps

### 1. Install Dependencies

Open PowerShell or Command Prompt in the `looma-frontend` folder:

```bash
npm install
```

If you encounter PowerShell execution policy errors, run:

```powershell
Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass
```

### 2. Install Tailwind Forms Plugin

```bash
npm install -D @tailwindcss/forms
```

### 3. Start Development Server

```bash
npm start
```

Visit: **http://localhost:4200**

---

## 📁 What's Included

- ✅ Angular 18 (Latest LTS)
- ✅ Tailwind CSS with Looma design system
- ✅ Responsive Header & Footer
- ✅ Home page with hero, collections, stories
- ✅ Routing setup for all pages
- ✅ Dark mode support
- ✅ Material Icons

---

## 🎨 Design System

```scss
Primary Color: #cf5417 (Terracotta)
Background Light: #f8f6f6
Background Dark: #211611
Font: Manrope
```

---

## 📄 Available Pages

| Route | Component | Status |
|-------|-----------|--------|
| `/` | Home | ✅ Complete |
| `/product/:id` | Product Detail | 🚧 Placeholder |
| `/artisan/:id` | Artisan Profile | 🚧 Placeholder |
| `/artisans` | Browse Artisans | 🚧 Placeholder |
| `/explore` | Explore Collections | 🚧 Placeholder |
| `/cart` | Shopping Cart | 🚧 Placeholder |
| `/checkout` | Checkout | 🚧 Placeholder |
| `/journal` | My Journal | 🚧 Placeholder |

---

## 🛠️ Common Commands

```bash
# Start dev server
npm start

# Build for production
npm run build

# Run in watch mode
npm run watch
```

---

## 🐛 Troubleshooting

### PowerShell Execution Policy Error

```powershell
Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass
```

### Port Already in Use

```bash
# Use a different port
ng serve --port 4300
```

### Module Not Found

```bash
# Clear cache and reinstall
rm -rf node_modules package-lock.json
npm install
```

---

## 📚 Next Steps

1. Review the home page at `http://localhost:4200`
2. Explore the code in `src/app/pages/home/`
3. Check the design system in `tailwind.config.js`
4. Start building out the placeholder pages
5. Add your backend API integration

---

## 💡 Tips

- Use Angular standalone components (already configured)
- Leverage Tailwind utility classes
- Follow the existing component structure
- Keep components small and focused
- Use lazy loading for routes (already set up)

---

## 📞 Need Help?

Check the main README.md for detailed documentation.

Happy coding! 🎉
