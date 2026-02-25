import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink, Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../../services/api.service';
import { AuthService } from '../../../services/auth.service';

interface Product {
  id: number;
  name: string;
  description: string;
  price: number;
  category: string;
  region: string;
  stockQuantity: number;
  inStock: boolean;
  images?: any[];
  createdAt: string;
}

@Component({
  selector: 'app-artisan-products',
  standalone: true,
  imports: [CommonModule, RouterLink, FormsModule],
  templateUrl: './products.component.html',
  styles: [`
    .stock-badge {
      @apply text-xs font-bold px-2 py-1 rounded-full;
    }
    .stock-in { @apply bg-green-100 text-green-700 dark:bg-green-900/30 dark:text-green-400; }
    .stock-low { @apply bg-yellow-100 text-yellow-700 dark:bg-yellow-900/30 dark:text-yellow-400; }
    .stock-out { @apply bg-red-100 text-red-700 dark:bg-red-900/30 dark:text-red-400; }
  `]
})
export class ArtisanProductsComponent implements OnInit {
  products: Product[] = [];
  filteredProducts: Product[] = [];
  loading = true;
  error: string | null = null;
  
  // Filters
  searchQuery = '';
  selectedCategory = '';
  selectedStockStatus = '';
  
  // Pagination
  currentPage = 1;
  itemsPerPage = 10;
  totalPages = 1;
  
  categories = ['Textiles', 'Ceramics', 'Woodwork', 'Metalware', 'Jewelry', 'Other'];
  stockStatuses = [
    { value: 'in-stock', label: 'In Stock' },
    { value: 'low-stock', label: 'Low Stock' },
    { value: 'out-of-stock', label: 'Out of Stock' }
  ];

  // Make Math available in template
  Math = Math;

  constructor(
    private apiService: ApiService,
    private authService: AuthService,
    private router: Router
  ) {}

  ngOnInit() {
    this.loadProducts();
  }

  loadProducts() {
    this.loading = true;
    this.error = null;
    
    const user = this.authService.getCurrentUser();
    if (!user?.isArtisan) {
      this.error = 'Artisan profile not found';
      this.loading = false;
      return;
    }

    // For now, get all products and filter by user
    // TODO: Update when backend has endpoint to get products by current user
    this.apiService.getProducts().subscribe({
      next: (response: any) => {
        // Filter products for current artisan (temporary until backend endpoint is ready)
        this.products = response;
        this.applyFilters();
        this.loading = false;
      },
      error: (err: any) => {
        console.error('Error loading products:', err);
        this.products = [];
        this.filteredProducts = [];
        this.loading = false;
      }
    });
  }

  applyFilters() {
    let filtered = [...this.products];

    // Search filter
    if (this.searchQuery) {
      const query = this.searchQuery.toLowerCase();
      filtered = filtered.filter(p => 
        p.name.toLowerCase().includes(query) ||
        p.description.toLowerCase().includes(query) ||
        p.category.toLowerCase().includes(query)
      );
    }

    // Category filter
    if (this.selectedCategory) {
      filtered = filtered.filter(p => p.category === this.selectedCategory);
    }

    // Stock status filter
    if (this.selectedStockStatus) {
      filtered = filtered.filter(p => {
        const status = this.getStockStatus(p);
        return status === this.selectedStockStatus;
      });
    }

    this.filteredProducts = filtered;
    this.totalPages = Math.ceil(filtered.length / this.itemsPerPage);
    this.currentPage = 1;
  }

  getPaginatedProducts(): Product[] {
    const start = (this.currentPage - 1) * this.itemsPerPage;
    const end = start + this.itemsPerPage;
    return this.filteredProducts.slice(start, end);
  }

  getStockStatus(product: Product): string {
    if (product.stockQuantity === 0) return 'out-of-stock';
    if (product.stockQuantity <= 5) return 'low-stock';
    return 'in-stock';
  }

  getStockLabel(product: Product): string {
    const status = this.getStockStatus(product);
    if (status === 'out-of-stock') return 'Out of Stock';
    if (status === 'low-stock') return 'Low Stock';
    return 'In Stock';
  }

  getStockClass(product: Product): string {
    const status = this.getStockStatus(product);
    if (status === 'out-of-stock') return 'stock-out';
    if (status === 'low-stock') return 'stock-low';
    return 'stock-in';
  }

  onSearch() {
    this.applyFilters();
  }

  onCategoryChange() {
    this.applyFilters();
  }

  onStockStatusChange() {
    this.applyFilters();
  }

  clearFilters() {
    this.searchQuery = '';
    this.selectedCategory = '';
    this.selectedStockStatus = '';
    this.applyFilters();
  }

  goToPage(page: number) {
    if (page >= 1 && page <= this.totalPages) {
      this.currentPage = page;
    }
  }

  editProduct(product: Product) {
    // TODO: Navigate to edit page
    alert(`Edit product: ${product.name} (Coming soon)`);
  }

  deleteProduct(product: Product) {
    if (!confirm(`Are you sure you want to delete "${product.name}"?`)) {
      return;
    }

    this.apiService.deleteProduct(product.id).subscribe({
      next: () => {
        this.loadProducts();
      },
      error: (err: any) => {
        console.error('Error deleting product:', err);
        alert('Failed to delete product. Please try again.');
      }
    });
  }

  createNewProduct() {
    this.router.navigate(['/artisan/products/create']);
  }
}
