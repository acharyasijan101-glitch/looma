import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { ApiService } from '../../services/api.service';

@Component({
  selector: 'app-explore',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './explore.component.html',
  styleUrl: './explore.component.css'
})
export class ExploreComponent implements OnInit {
  searchQuery = '';
  categories = ['Ceramics', 'Textiles', 'Woodwork', 'Jewelry'];
  regions = [
    { name: 'Andean Highlands', country: 'Peru', image: 'https://via.placeholder.com/600x400' },
    { name: 'Oaxaca Valley', country: 'Mexico', image: 'https://via.placeholder.com/400x400' },
    { name: 'Kyoto Prefecture', country: 'Japan', image: 'https://via.placeholder.com/400x400' }
  ];
  recentSearches = ['Andean Wool', 'Black Clay Pottery', 'Indigo Dye'];

  constructor(
    private apiService: ApiService,
    public router: Router
  ) {}

  ngOnInit() {}

  search() {
    if (this.searchQuery.trim()) {
      this.router.navigate(['/'], { queryParams: { search: this.searchQuery } });
    }
  }

  clearSearches() {
    this.recentSearches = [];
  }

  searchRecent(query: string) {
    this.searchQuery = query;
    this.search();
  }

  exploreCategory(category: string) {
    this.router.navigate(['/'], { queryParams: { category } });
  }

  exploreRegion(region: string) {
    this.router.navigate(['/'], { queryParams: { region } });
  }
}
