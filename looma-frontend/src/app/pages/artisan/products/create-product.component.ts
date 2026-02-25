import { Component, ViewChild, ElementRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { ApiService } from '../../../services/api.service';
import { AuthService } from '../../../services/auth.service';

interface ProductImage {
  id: string;
  url: string;
  file?: File;
  isCover: boolean;
  order: number;
}

interface ProductForm {
  name: string;
  description: string;
  category: string;
  region: string;
  price: number;
  currency: string;
  stockQuantity: number;
  lowStockThreshold: number;
  weight: number;
  length: number;
  width: number;
  height: number;
  images: ProductImage[];
  videoUrl: string;
}

@Component({
  selector: 'app-create-product',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="min-h-screen bg-background-light dark:bg-background-dark p-8">
      <div class="max-w-4xl mx-auto">
        <div class="mb-8">
          <h1 class="text-3xl font-bold mb-2">Add New Product</h1>
          <p class="text-slate-600 dark:text-slate-400">Step {{currentStep}} of 3 - {{stepTitles[currentStep - 1]}}</p>
        </div>
        
        <!-- Progress Bar -->
        <div class="w-full bg-slate-200 dark:bg-slate-800 h-2 rounded-full mb-8">
          <div class="bg-primary h-full rounded-full transition-all" [style.width.%]="(currentStep / 3) * 100"></div>
        </div>
        
        <!-- Step 1: Basic Information -->
        <div *ngIf="currentStep === 1" class="bg-white dark:bg-slate-900 rounded-xl p-8 shadow-sm">
          <h2 class="text-2xl font-bold mb-6">Basic Information</h2>
          
          <div class="space-y-6">
            <div>
              <label class="block text-sm font-bold mb-2">Product Name *</label>
              <input 
                [(ngModel)]="productForm.name" 
                placeholder="e.g., Hand-woven Alpaca Scarf" 
                class="w-full p-3 border border-slate-300 dark:border-slate-700 rounded-lg focus:ring-2 focus:ring-primary dark:bg-slate-800"/>
            </div>
            
            <div>
              <label class="block text-sm font-bold mb-2">Description *</label>
              <textarea 
                [(ngModel)]="productForm.description" 
                placeholder="Describe your product, materials, and craftsmanship..." 
                rows="4"
                class="w-full p-3 border border-slate-300 dark:border-slate-700 rounded-lg focus:ring-2 focus:ring-primary dark:bg-slate-800"></textarea>
            </div>
            
            <div class="grid grid-cols-2 gap-4">
              <div>
                <label class="block text-sm font-bold mb-2">Category *</label>
                <select 
                  [(ngModel)]="productForm.category"
                  class="w-full p-3 border border-slate-300 dark:border-slate-700 rounded-lg focus:ring-2 focus:ring-primary dark:bg-slate-800">
                  <option value="">Select category</option>
                  <option value="Textiles">Textiles</option>
                  <option value="Ceramics">Ceramics</option>
                  <option value="Woodwork">Woodwork</option>
                  <option value="Metalware">Metalware</option>
                  <option value="Jewelry">Jewelry</option>
                  <option value="Other">Other</option>
                </select>
              </div>
              
              <div>
                <label class="block text-sm font-bold mb-2">Region *</label>
                <input 
                  [(ngModel)]="productForm.region" 
                  placeholder="e.g., Peru, Oaxaca" 
                  class="w-full p-3 border border-slate-300 dark:border-slate-700 rounded-lg focus:ring-2 focus:ring-primary dark:bg-slate-800"/>
              </div>
            </div>
          </div>
          
          <div class="flex justify-between mt-8">
            <button (click)="goBack()" class="px-6 py-3 border border-slate-300 dark:border-slate-700 rounded-lg font-bold hover:bg-slate-100 dark:hover:bg-slate-800">Cancel</button>
            <button (click)="nextStep()" [disabled]="!canProceed()" class="px-8 py-3 bg-primary text-white rounded-lg font-bold hover:bg-primary/90 disabled:opacity-50 disabled:cursor-not-allowed">Continue</button>
          </div>
        </div>

        <!-- Step 2: Pricing & Inventory -->
        <div *ngIf="currentStep === 2" class="bg-white dark:bg-slate-900 rounded-xl p-8 shadow-sm">
          <h2 class="text-2xl font-bold mb-6">Pricing & Inventory</h2>
          
          <div class="space-y-6">
            <div class="grid grid-cols-2 gap-4">
              <div>
                <label class="block text-sm font-bold mb-2">Price (USD) *</label>
                <div class="relative">
                  <span class="absolute left-3 top-1/2 -translate-y-1/2 text-slate-500">$</span>
                  <input 
                    [(ngModel)]="productForm.price" 
                    type="number" 
                    step="0.01"
                    placeholder="0.00" 
                    class="w-full pl-8 p-3 border border-slate-300 dark:border-slate-700 rounded-lg focus:ring-2 focus:ring-primary dark:bg-slate-800"/>
                </div>
              </div>
              
              <div>
                <label class="block text-sm font-bold mb-2">Stock Quantity *</label>
                <input 
                  [(ngModel)]="productForm.stockQuantity" 
                  type="number" 
                  placeholder="Units available" 
                  class="w-full p-3 border border-slate-300 dark:border-slate-700 rounded-lg focus:ring-2 focus:ring-primary dark:bg-slate-800"/>
              </div>
            </div>
            
            <div class="grid grid-cols-4 gap-4">
              <div>
                <label class="block text-sm font-bold mb-2">Weight (kg)</label>
                <input 
                  [(ngModel)]="productForm.weight" 
                  type="number" 
                  step="0.01"
                  placeholder="0.0" 
                  class="w-full p-3 border border-slate-300 dark:border-slate-700 rounded-lg focus:ring-2 focus:ring-primary dark:bg-slate-800"/>
              </div>
              <div>
                <label class="block text-sm font-bold mb-2">Length (cm)</label>
                <input 
                  [(ngModel)]="productForm.length" 
                  type="number" 
                  placeholder="0" 
                  class="w-full p-3 border border-slate-300 dark:border-slate-700 rounded-lg focus:ring-2 focus:ring-primary dark:bg-slate-800"/>
              </div>
              <div>
                <label class="block text-sm font-bold mb-2">Width (cm)</label>
                <input 
                  [(ngModel)]="productForm.width" 
                  type="number" 
                  placeholder="0" 
                  class="w-full p-3 border border-slate-300 dark:border-slate-700 rounded-lg focus:ring-2 focus:ring-primary dark:bg-slate-800"/>
              </div>
              <div>
                <label class="block text-sm font-bold mb-2">Height (cm)</label>
                <input 
                  [(ngModel)]="productForm.height" 
                  type="number" 
                  placeholder="0" 
                  class="w-full p-3 border border-slate-300 dark:border-slate-700 rounded-lg focus:ring-2 focus:ring-primary dark:bg-slate-800"/>
              </div>
            </div>
          </div>
          
          <div class="flex justify-between mt-8">
            <button (click)="previousStep()" class="px-6 py-3 border border-slate-300 dark:border-slate-700 rounded-lg font-bold hover:bg-slate-100 dark:hover:bg-slate-800">Back</button>
            <button (click)="nextStep()" [disabled]="!canProceed()" class="px-8 py-3 bg-primary text-white rounded-lg font-bold hover:bg-primary/90 disabled:opacity-50">Continue</button>
          </div>
        </div>

        <!-- Step 3: Media Upload -->
        <div *ngIf="currentStep === 3" class="bg-white dark:bg-slate-900 rounded-xl p-8 shadow-sm">
          <h2 class="text-2xl font-bold mb-6">Product Images</h2>
          
          <div 
            (click)="fileInput.click()" 
            (drop)="onDrop($event)" 
            (dragover)="onDragOver($event)" 
            (dragleave)="onDragLeave($event)" 
            [ngClass]="{'border-primary bg-primary/5': isDragging, 'border-slate-300 dark:border-slate-700': !isDragging}"
            class="border-2 border-dashed rounded-xl p-12 text-center cursor-pointer hover:border-primary/50 hover:bg-primary/5 transition-all mb-6">
            <div class="flex flex-col items-center">
              <span class="material-symbols-outlined text-5xl text-primary mb-4">add_photo_alternate</span>
              <p class="font-bold text-lg mb-2">Drop images here or click to upload</p>
              <p class="text-sm text-slate-500">JPG, PNG, WEBP (Max 5MB each)</p>
            </div>
          </div>
          
          <input #fileInput type="file" accept="image/*" multiple (change)="onFileSelected($event)" class="hidden"/>
          
          <div *ngIf="productForm.images.length > 0" class="grid grid-cols-2 md:grid-cols-4 gap-4 mb-6">
            <div *ngFor="let img of productForm.images; let i = index" class="relative group">
              <img [src]="img.url" class="w-full h-32 object-cover rounded-lg border-2" [class.border-primary]="img.isCover" [class.border-slate-200]="!img.isCover"/>
              <div *ngIf="img.isCover" class="absolute top-2 left-2 bg-primary text-white text-xs font-bold px-2 py-1 rounded">Cover</div>
              <div class="absolute inset-0 bg-black/50 opacity-0 group-hover:opacity-100 transition-opacity rounded-lg flex items-center justify-center gap-2">
                <button *ngIf="!img.isCover" (click)="setCoverImage(img.id)" class="p-2 bg-white rounded hover:bg-primary hover:text-white" title="Set as cover">
                  <span class="material-symbols-outlined text-sm">star</span>
                </button>
                <button (click)="removeImage(img.id)" class="p-2 bg-white text-red-500 rounded hover:bg-red-500 hover:text-white" title="Remove">
                  <span class="material-symbols-outlined text-sm">delete</span>
                </button>
              </div>
            </div>
          </div>
          
          <div *ngIf="error" class="bg-red-50 dark:bg-red-900/20 border border-red-200 text-red-600 px-4 py-3 rounded-lg mb-4">{{error}}</div>
          <div *ngIf="success" class="bg-green-50 dark:bg-green-900/20 border border-green-200 text-green-600 px-4 py-3 rounded-lg mb-4">{{success}}</div>
          
          <div class="flex justify-between mt-8">
            <button (click)="previousStep()" class="px-6 py-3 border border-slate-300 dark:border-slate-700 rounded-lg font-bold hover:bg-slate-100 dark:hover:bg-slate-800">Back</button>
            <button (click)="publishProduct()" [disabled]="creating || !canProceed()" class="px-8 py-3 bg-primary text-white rounded-lg font-bold hover:bg-primary/90 disabled:opacity-50">
              {{creating ? 'Publishing...' : 'Publish Product'}}
            </button>
          </div>
        </div>
      </div>
    </div>
  `
})
export class CreateProductComponent {
  @ViewChild('fileInput') fileInput!: ElementRef<HTMLInputElement>;
  
  currentStep = 1;
  stepTitles = ['General Information', 'Pricing & Inventory', 'Media & Preview'];
  creating = false;
  error: string | null = null;
  success: string | null = null;
  isDragging = false;

  productForm: ProductForm = {
    name: '',
    description: '',
    category: '',
    region: '',
    price: 0,
    currency: 'USD',
    stockQuantity: 0,
    lowStockThreshold: 5,
    weight: 0,
    length: 0,
    width: 0,
    height: 0,
    images: [],
    videoUrl: ''
  };

  constructor(
    private router: Router,
    private apiService: ApiService,
    private authService: AuthService
  ) {}

  goBack() {
    this.router.navigate(['/artisan/products']);
  }

  previousStep() {
    if (this.currentStep > 1) {
      this.currentStep--;
    }
  }

  nextStep() {
    if (this.canProceed() && this.currentStep < 3) {
      this.currentStep++;
    }
  }

  canProceed(): boolean {
    if (this.currentStep === 1) {
      return !!(this.productForm.name && this.productForm.description && 
                this.productForm.category && this.productForm.region);
    }
    if (this.currentStep === 2) {
      return this.productForm.price > 0 && this.productForm.stockQuantity >= 0;
    }
    if (this.currentStep === 3) {
      return this.productForm.images.length > 0;
    }
    return true;
  }

  saveDraft() {
    alert('Draft saved! (Feature coming soon)');
  }

  // Image handling methods
  onDragOver(event: DragEvent) {
    event.preventDefault();
    event.stopPropagation();
    this.isDragging = true;
  }

  onDragLeave(event: DragEvent) {
    event.preventDefault();
    event.stopPropagation();
    this.isDragging = false;
  }

  onDrop(event: DragEvent) {
    event.preventDefault();
    event.stopPropagation();
    this.isDragging = false;

    const files = event.dataTransfer?.files;
    if (files) {
      this.handleFiles(files);
    }
  }

  onFileSelected(event: any) {
    const files = event.target.files;
    if (files) {
      this.handleFiles(files);
    }
  }

  handleFiles(files: FileList) {
    Array.from(files).forEach((file, index) => {
      if (file.type.startsWith('image/')) {
        const reader = new FileReader();
        reader.onload = (e: any) => {
          const newImage: ProductImage = {
            id: Date.now().toString() + index,
            url: e.target.result,
            file: file,
            isCover: this.productForm.images.length === 0,
            order: this.productForm.images.length
          };
          this.productForm.images.push(newImage);
        };
        reader.readAsDataURL(file);
      }
    });
  }

  setCoverImage(imageId: string) {
    this.productForm.images.forEach(img => {
      img.isCover = img.id === imageId;
    });
  }

  removeImage(imageId: string) {
    const index = this.productForm.images.findIndex(img => img.id === imageId);
    if (index > -1) {
      const wasCover = this.productForm.images[index].isCover;
      this.productForm.images.splice(index, 1);
      
      if (wasCover && this.productForm.images.length > 0) {
        this.productForm.images[0].isCover = true;
      }
    }
  }

  getCoverImage(): ProductImage | null {
    return this.productForm.images.find(img => img.isCover) || null;
  }

  publishProduct() {
    if (!this.canProceed()) {
      this.error = 'Please fill in all required fields';
      return;
    }

    this.creating = true;
    this.error = null;
    this.success = null;

    const user = this.authService.getCurrentUser();
    if (!user) {
      this.error = 'You must be logged in to create products';
      this.creating = false;
      return;
    }

    // Get artisan ID - for now, we'll fetch it from the artisans endpoint
    this.apiService.getArtisans().subscribe({
      next: (artisans: any[]) => {
        // Find artisan for current user
        const artisan = artisans.find(a => a.userId === user.userId);
        
        if (!artisan) {
          this.error = 'Artisan profile not found. Please contact support.';
          this.creating = false;
          return;
        }

        const productData = {
          Name: this.productForm.name,
          Description: this.productForm.description,
          Price: this.productForm.price,
          Category: this.productForm.category,
          Region: this.productForm.region,
          StockQuantity: this.productForm.stockQuantity,
          InStock: this.productForm.stockQuantity > 0,
          ArtisanId: artisan.id
        };

        console.log('Sending product data:', productData);
        console.log('Artisan found:', artisan);

        this.apiService.createProduct(productData).subscribe({
          next: (response: any) => {
            this.success = 'Product published successfully!';
            this.creating = false;
            setTimeout(() => {
              this.router.navigate(['/artisan/products']);
            }, 2000);
          },
          error: (err: any) => {
            console.error('Full error object:', err);
            console.error('Error details:', err.error);
            console.error('Validation errors:', err.error?.errors);
            
            // Extract validation errors if available
            if (err.error?.errors) {
              const errorMessages = Object.keys(err.error.errors)
                .map(key => `${key}: ${err.error.errors[key].join(', ')}`)
                .join('; ');
              this.error = `Validation errors: ${errorMessages}`;
            } else {
              this.error = err.error?.title || err.error?.message || 'Failed to create product. Please try again.';
            }
            
            this.creating = false;
          }
        });
      },
      error: (err: any) => {
        console.error('Error fetching artisan profile:', err);
        this.error = 'Failed to load artisan profile. Please try again.';
        this.creating = false;
      }
    });
  }
}
