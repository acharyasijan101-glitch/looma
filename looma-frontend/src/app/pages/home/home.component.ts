import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { ApiService } from '../../services/api.service';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './home.component.html',
  styleUrls: ['./home.component.scss']
})
export class HomeComponent implements OnInit {
  collections: any[] = [];
  stories: any[] = [];
  loading = true;
  error: string | null = null;

  constructor(private apiService: ApiService) {}

  ngOnInit() {
    this.loadFeaturedProducts();
    this.loadStories();
  }

  loadFeaturedProducts() {
    this.apiService.getFeaturedProducts().subscribe({
      next: (products) => {
        console.log('Loaded products from API:', products);
        // Map backend products to collection format
        this.collections = products.slice(0, 3).map((product: any) => ({
          id: product.id,
          title: product.name,
          subtitle: product.category,
          image: product.images && product.images.length > 0 
            ? product.images[0].imageUrl 
            : 'https://via.placeholder.com/400x600'
        }));
        this.loading = false;
      },
      error: (err) => {
        console.error('Error loading products from API:', err);
        this.error = 'Using fallback data (API not available)';
        this.loadFallbackCollections();
        this.loading = false;
      }
    });
  }

  loadStories() {
    // Mock stories data (can be replaced with API call later)
    this.stories = [
      {
        title: 'Preserving the 1,000-Year-Old Stitch',
        excerpt: 'How remote villages are maintaining embroidery techniques once lost to time.',
        readTime: '5 min read',
        image: 'https://lh3.googleusercontent.com/aida-public/AB6AXuBXVV9QTB7ImwdDYQu5LIe0y-oxTFZ6p1PLDDMI23TmHPFLFDR1nVKjBoIfxaT4YX_Pqe7waf8KO_BtPzAF6WcOb93eVLHJTyvamXU4DCjGm_mtLH5CPEkMogaOwkf0RMsBA4boc9Y_N_KvLhfyPpbrpDoYMtohBf9DFmVIKpT9BB6QPT7Hex12XvlkgTcgh7PruI3N_Ucb64hfZWTIAIhD1zo77d6F-MthP6EIkZlXd2bV4452tIMnY14nacY5UPV8kTwrLnnw8gI'
      },
      {
        title: 'Rhythms of the Loom: Sound of Craft',
        excerpt: 'The rhythmic clatter of the pedal-loom serves as the heartbeat of this Andean valley community.',
        readTime: '8 min read',
        image: 'https://lh3.googleusercontent.com/aida-public/AB6AXuBOLta6jn5SO3azoTvfFPT2EeRv-VwF5RXMeP2YqDYwKsyrF-bMnJtyDqSETWrQF64xv4rD7TGhW3xcv8cBLYmggXTuF8-V7QBkV82o-4Df4zn_Ov4nvYlP2iX8CipmecOF6k0YAx1MGRRR0s-A9gLqYgYYCXHd5bw-q1iczf7K_zaoiQW0d3ycPDVPcWBjNtyLBROG3j_i88IGOHCpjucdwwsToXBE8avy950FhBTva1-YSEU9-B_Yxp4hbMn4K-YhTfbZwrb1NGo'
      },
      {
        title: 'Sustainable Dyeing: The Color of Rain',
        excerpt: 'Exploring how rainwater harvesting is revolutionizing traditional pigment production.',
        readTime: '4 min read',
        image: 'https://lh3.googleusercontent.com/aida-public/AB6AXuCPqESNNxhWKG44HYOpardHue-VF2rce8IBFScw2YJAp8Hbgp9xij9cyQckUfDyfS_Pl45SMqkj6D_ectGWwdN4VXiCB_Cc2OJn4vJLTuQStbqUuNphR7KHLjzcAqkZURihuBL6ldg4stIxfoU7GxK6UGN2NvMF7ja75nuP3kox19oSNgTJ7kkqQyRBRisQqhefPywfhhX1Xdo-7vNFgFSOWEDqxqKbL6FSv3yMl9B2Nk83YrLw40cYfKzRBC6oVtFCt8HNgntarq8'
      }
    ];
  }

  loadFallbackCollections() {
    // Fallback data if API fails
    this.collections = [
      {
        id: 1,
        title: 'Ceramic Soul',
        subtitle: 'Hand-thrown in Oaxaca',
        image: 'https://lh3.googleusercontent.com/aida-public/AB6AXuCxO9DTneotkS9BS6YTLA_wuYP6W-LA_uVBFGrhuPlLyotZQOHyrjS0smkWSFi2RZ7mpqU2-rWnV_XCT3uO_IJd-bDRYDobpyoh03wCaCymZ9d0F09ddOcLSaY_Xb0OrViAhy0cBfkUm5jCbPvjcBhAD9DgHMWIbx6vqVfA9xWDV3MkmIs5m5iOv620v8oi21sXeFyEQ9ldFGOjbwzHaXhqf1G_BYAmp9kISGtloP691o2d9SwenKI-trTmBeBM1xj4KivNffNerHY'
      },
      {
        id: 2,
        title: 'Indigo Roots',
        subtitle: 'Ancient dyeing techniques',
        image: 'https://lh3.googleusercontent.com/aida-public/AB6AXuAzYqzf-CrJHLpHRgkISEONJ5XClMIPZqXGKJ9gIffh7oWUJ7fs08Xqev316gW94m8KPf4-24qVMkLHn9TiGLgLyfp6Iyz4VsUMkETk6r0JWxOqnFBzuIYXB4pwLV-96PCJqvJ3QyawWzNnvnS6XHRddyn4AxE3SqDOv5LS2OohLJqTfixSHlcEnmTzBvFc1pAKcyL3r8Yc2opDcJwWGtYUSJpRxsCX1GE6tblesJe1lE6q-4PlFGb5WD-exQcULsjiRUu3580m1DI'
      },
      {
        id: 3,
        title: "The Weaver's Loom",
        subtitle: 'Masterpieces of the Atlas',
        image: 'https://lh3.googleusercontent.com/aida-public/AB6AXuDIIesuU_7_MNRk_ng2h41Q0RKY0ZNe2F9j1mAE8FkWXmtkW7qH9uiAEaqx-xRokQKY94YEo4kowQRHM9qR_aAiDqgbAZmdG4WDOGuQOdyaP10HQCNN7U-LJjNDoiah1QcJQie7ilqM1psk2lm0slJpG54RoD7QPy0_t2dDj8aeReAe7mkQ8IPe8acIdLCUiGbqhjtIUZZxrudeojyMFouMgxZUZOwbT86fWzfjAYJG-U1iSWZiO9_GaC2GiK9xdMlGKtRo3Z9OgI0'
      }
    ];
  }
}
