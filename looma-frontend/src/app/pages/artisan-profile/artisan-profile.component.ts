import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { ApiService } from '../../services/api.service';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-artisan-profile',
  standalone: true,
  imports: [CommonModule, RouterLink],
  template: `
    <div class="min-h-screen bg-background-light dark:bg-background-dark p-8">
      <div class="max-w-4xl mx-auto">
        <button (click)="goBack()" class="mb-8 flex items-center gap-2 text-primary hover:underline">
          <span class="material-symbols-outlined">arrow_back</span>
          Back
        </button>
        
        <!-- Loading State -->
        <div *ngIf="loading" class="text-center py-12">
          <div class="animate-spin rounded-full h-12 w-12 border-b-2 border-primary mx-auto"></div>
          <p class="mt-4 text-slate-600 dark:text-slate-400">Loading artisan profile...</p>
        </div>

        <!-- Error State -->
        <div *ngIf="error && !loading" class="text-center py-12">
          <span class="material-symbols-outlined text-red-500 text-5xl">error</span>
          <p class="mt-4 text-red-600 dark:text-red-400">{{ error }}</p>
          <button (click)="loadArtisan()" class="mt-4 bg-primary text-white px-6 py-2 rounded-lg hover:bg-primary/90">
            Retry
          </button>
        </div>

        <!-- Artisan Profile -->
        <div *ngIf="artisan && !loading" class="bg-white dark:bg-slate-800 rounded-xl p-8 shadow-lg">
          <div class="flex items-start gap-6 mb-8">
            <img [src]="artisan.profileImage" [alt]="artisan.name" class="w-32 h-32 rounded-full object-cover border-4 border-primary"/>
            <div class="flex-1">
              <span class="text-primary font-bold text-sm uppercase">{{artisan.title}}</span>
              <h1 class="text-4xl font-bold mb-2">{{artisan.name}}</h1>
              <p class="text-slate-600 dark:text-slate-400 flex items-center gap-2">
                <span class="material-symbols-outlined">location_on</span>
                {{artisan.location}}, {{artisan.country}}
              </p>
              <div *ngIf="artisan.isVerified" class="mt-2 inline-flex items-center gap-1 bg-green-100 dark:bg-green-900/30 text-green-700 dark:text-green-400 px-3 py-1 rounded-full text-sm">
                <span class="material-symbols-outlined text-sm">verified</span>
                Verified Artisan
              </div>
            </div>
          </div>

          <div class="prose dark:prose-invert max-w-none mb-8">
            <p class="text-lg">{{artisan.bio}}</p>
            <p>{{artisan.description}}</p>
            <blockquote class="border-l-4 border-primary pl-4 italic">"{{artisan.quote}}"</blockquote>
          </div>

          <!-- Stats -->
          <div *ngIf="artisan.stats && artisan.stats.length > 0" class="grid grid-cols-3 gap-4 mb-8">
            <div *ngFor="let stat of artisan.stats" class="text-center p-4 bg-primary/5 rounded-lg">
              <span class="material-symbols-outlined text-primary text-3xl">{{stat.icon}}</span>
              <div class="text-2xl font-bold mt-2">{{stat.value}}</div>
              <div class="text-sm text-slate-600 dark:text-slate-400">{{stat.label}}</div>
            </div>
          </div>

          <!-- Actions -->
          <div class="flex gap-4">
            <button 
              (click)="viewProducts()" 
              class="flex-1 bg-primary text-white py-3 rounded-lg font-bold hover:bg-primary/90 transition-colors">
              View Products ({{artisan.products?.length || 0}})
            </button>
            <button 
              *ngIf="isAuthenticated"
              (click)="toggleFollow()" 
              [disabled]="followLoading"
              class="px-6 py-3 border-2 border-primary rounded-lg font-bold transition-colors"
              [ngClass]="isFollowing ? 'bg-primary text-white' : 'text-primary hover:bg-primary/5'">
              {{ followLoading ? 'Loading...' : (isFollowing ? 'Following' : 'Follow') }}
            </button>
            <button 
              *ngIf="!isAuthenticated"
              routerLink="/login"
              class="px-6 py-3 border-2 border-primary text-primary rounded-lg font-bold hover:bg-primary/5 transition-colors">
              Login to Follow
            </button>
          </div>

          <!-- Products Section -->
          <div *ngIf="artisan.products && artisan.products.length > 0" class="mt-8 pt-8 border-t border-slate-200 dark:border-slate-700">
            <h3 class="text-2xl font-bold mb-4">Products by {{artisan.name}}</h3>
            <div class="grid grid-cols-2 md:grid-cols-3 gap-4">
              <div *ngFor="let product of artisan.products.slice(0, 6)" 
                   [routerLink]="['/product', product.id]"
                   class="cursor-pointer group">
                <div class="aspect-square rounded-lg overflow-hidden mb-2">
                  <img 
                    [src]="product.images && product.images.length > 0 ? product.images[0].imageUrl : 'https://via.placeholder.com/300'" 
                    [alt]="product.name"
                    class="w-full h-full object-cover group-hover:scale-110 transition-transform duration-300">
                </div>
                <h4 class="font-bold text-sm">{{product.name}}</h4>
                <p class="text-primary font-bold">\${{product.price}}</p>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  `
})
export class ArtisanProfileComponent implements OnInit {
  artisan: any = null;
  loading = true;
  error: string | null = null;
  isFollowing = false;
  followLoading = false;
  isAuthenticated = false;

  constructor(
    private route: ActivatedRoute,
    private apiService: ApiService,
    private authService: AuthService
  ) {}

  ngOnInit() {
    this.isAuthenticated = this.authService.isAuthenticated();
    this.loadArtisan();
  }

  loadArtisan() {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    if (!id || isNaN(id)) {
      this.error = 'Invalid artisan ID';
      this.loading = false;
      return;
    }

    this.loading = true;
    this.error = null;

    this.apiService.getArtisan(id).subscribe({
      next: (data) => {
        console.log('Loaded artisan from API:', data);
        
        // Transform API data to match component expectations
        this.artisan = {
          id: data.id,
          name: `${data.userId}`, // We'll need to get user name from User table
          title: data.title,
          location: data.location,
          country: data.country,
          profileImage: data.profileImage,
          heroImage: data.heroImage,
          bio: data.bio,
          description: data.description,
          quote: data.quote,
          isVerified: data.isVerified,
          products: data.products || [],
          stats: data.stats || []
        };
        
        this.loading = false;
        
        // Check if following
        if (this.isAuthenticated) {
          this.checkFollowStatus(id);
        }
      },
      error: (err) => {
        console.error('Error loading artisan:', err);
        this.error = 'Failed to load artisan profile. Please try again.';
        this.loading = false;
      }
    });
  }

  checkFollowStatus(artisanId: number) {
    this.apiService.isFollowingArtisan(artisanId).subscribe({
      next: (response) => {
        this.isFollowing = response.isFollowing;
      },
      error: (err) => {
        console.error('Error checking follow status:', err);
      }
    });
  }

  toggleFollow() {
    if (!this.isAuthenticated) return;

    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.followLoading = true;

    const action = this.isFollowing 
      ? this.apiService.unfollowArtisan(id)
      : this.apiService.followArtisan(id);

    action.subscribe({
      next: () => {
        this.isFollowing = !this.isFollowing;
        this.followLoading = false;
      },
      error: (err) => {
        console.error('Error toggling follow:', err);
        this.followLoading = false;
        alert('Failed to update follow status. Please try again.');
      }
    });
  }

  viewProducts() {
    // Scroll to products section or navigate
    const productsSection = document.querySelector('.mt-8.pt-8');
    if (productsSection) {
      productsSection.scrollIntoView({ behavior: 'smooth' });
    }
  }

  goBack() {
    window.history.back();
  }
}
