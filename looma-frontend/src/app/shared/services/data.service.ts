import { Injectable } from '@angular/core';
import { Product, Artisan, Story } from '../models/product.model';

@Injectable({
  providedIn: 'root'
})
export class DataService {
  
  private products: Product[] = [
    {
      id: 1,
      name: 'Terracotta Vase',
      description: 'Hand-fired organic clay with a natural matte finish, created by artisans in Tuscany.',
      price: 85.00,
      images: ['https://lh3.googleusercontent.com/aida-public/AB6AXuCQH_foviAV3e2hBW9dG_bKprEM7acWLADTZ755mcg-eCQsSRbOHa_XyF9QuNumcvIRBjvCdwLkMPoO51TgkeiiWow5JUkYKjOj7FdgeZGFRO7nuqNTbKTGQKjhaU8VVPb0iaQahTaMXXxN_e3xPyqRt81VvuX2IVJiw6BGg6UPPn784yd40f3pe9DlAucl8EDbhxJURNYmAFss2ng6Zp1lE9o-yepL575GHjG5gzVp0CJv5TMH-_IIEFvdwjj7oG9hPdlZ5jpMKYU'],
      category: 'Ceramics',
      artisan: { id: 2, name: 'Mateo Ceramics', location: 'Tuscany, Italy' },
      region: 'Mediterranean',
      materials: ['Organic Clay', 'Natural Glaze'],
      dimensions: { height: '25cm', width: '15cm', weight: '1.2kg' },
      inStock: true,
      featured: true
    },
    {
      id: 2,
      name: 'Indigo Khadi Throw',
      description: 'Traditional hand-spun natural cotton dyed with organic vegetable indigo.',
      price: 120.00,
      images: ['https://lh3.googleusercontent.com/aida-public/AB6AXuDw26B0fruhLYhqiZX5Of0FtrkJ9ubcBPnDvQz8INWd2eRmapjK_b6Sz3XLwz5Sio_YQAKkBcWx4s3vAqGdwgplBKoFWxeiyQ0RtChTJk_uAa_gvmWekAW1sxyIKXT38vQY4NjeTm0_kOl_Irym5mRASYuEIyQA7ZWZbYe2ouYMZ0zJ1sICYy0OuEnQGwakCRWaF0sbOepJLYTQvB0gzI_ixMEFw5FmR-L29bGByPiIusQ8ceA6X3uF9TM7xFVI8k_DIlq-HrrCDrQ'],
      category: 'Textiles',
      artisan: { id: 1, name: 'Elena Rodriguez', location: 'Oaxaca, Mexico' },
      region: 'Latin America',
      materials: ['Hand-spun Cotton', 'Natural Indigo'],
      inStock: true,
      featured: true
    }
  ];

  private artisans: Artisan[] = [
    {
      id: 1,
      name: 'Elena Rodriguez',
      title: 'Master Weaver',
      location: 'Oaxaca',
      country: 'Mexico',
      heroImage: 'https://lh3.googleusercontent.com/aida-public/AB6AXuB0aQ0WSvz8Nnx2UXrjKXHlO7nky22odklN32O9mwTUJBGGXthDQmprTLGNxdMJ__6ZhQ-OId0TVEJzNmWaszR-rCptrBgppix2xeNtHK54WBLLggaqa1L1olFrOCvneLQSkDiXrE8L_v4CNqSoAeKfb7vIVrdvmMFy-Ywu0qJ7UNhVlorqW8zjt8RoaMZ2ybiHk-fXfSO21kmumXKu71PXjxeResPuxJvZ_rerXUs5MMdVkcKQJ2lEyef_owrHtdn2ZBW0jbqxO_0',
      profileImage: 'https://lh3.googleusercontent.com/aida-public/AB6AXuBMxhFeoMQDOdlMwMIjBRVhfdS3g4L9YY0d5Vrxt0Xo5-xYP3UobkGGVP8hzG_28NV1Z297hdohIux7bReMmtom83OpN7w8oaQePrc43Z48QFRRTJEFPd55aoH7hNIarrZjsK9ST0nX8m6iUTNCFme7LeP-0u0Fe2JwGRDJomZYVnGTwJ2AkAQq4LRrWoisvZziaZNv39Nn0uD3yV7gnZEl_pJmB5PUGLAk49wCACLCQ2Pha6qUrcMhv62G9u5xsSqGEUumswob56o',
      bio: 'Elena began her journey at the age of six, learning the rhythmic dance of the backstrap loom from her grandmother.',
      description: 'Today, she preserves five centuries of Zapotec weaving traditions.',
      quote: 'When you wear a Looma piece, you carry the history of my village.',
      stats: [
        { icon: 'family_history', value: '3', label: 'Generations' },
        { icon: 'groups', value: '15+', label: 'Families' },
        { icon: 'eco', value: '100%', label: 'Organic' }
      ],
      works: [],
      techniques: [],
      certifications: [],
      productsCount: 24,
      followersCount: 1250
    }
  ];

  getProducts(): Product[] {
    return this.products;
  }

  getProduct(id: number): Product | undefined {
    return this.products.find(p => p.id === id);
  }

  getArtisans(): Artisan[] {
    return this.artisans;
  }

  getArtisan(id: number): Artisan | undefined {
    return this.artisans.find(a => a.id === id);
  }
}
