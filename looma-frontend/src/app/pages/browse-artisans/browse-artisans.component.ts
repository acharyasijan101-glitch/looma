import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterModule } from '@angular/router';
import { ApiService } from '../../services/api.service';

@Component({
  selector: 'app-browse-artisans',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './browse-artisans.component.html',
  styleUrl: './browse-artisans.component.css'
})
export class BrowseArtisansComponent implements OnInit {
  artisans: any[] = [];
  loading = true;
  selectedCategory = 'All';
  categories = ['All', 'Ceramics', 'Textiles', 'Woodwork', 'Metalware'];

  constructor(
    private apiService: ApiService,
    public router: Router
  ) {}

  ngOnInit() {
    this.loadArtisans();
  }

  loadArtisans() {
    this.loading = true;
    this.apiService.getArtisans().subscribe({
      next: (data) => {
        this.artisans = data;
        this.loading = false;
      },
      error: (err) => {
        console.error('Failed to load artisans', err);
        this.loading = false;
      }
    });
  }

  selectCategory(category: string) {
    this.selectedCategory = category;
    // Filter logic can be added here
  }

  goToArtisan(id: number) {
    this.router.navigate(['/artisan', id]);
  }

  goBack() {
    this.router.navigate(['/']);
  }
}
