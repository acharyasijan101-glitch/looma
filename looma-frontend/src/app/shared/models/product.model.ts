export interface Product {
  id: number;
  name: string;
  description: string;
  price: number;
  images: string[];
  category: string;
  artisan: {
    id: number;
    name: string;
    location: string;
  };
  region: string;
  materials: string[];
  dimensions?: {
    height?: string;
    width?: string;
    depth?: string;
    weight?: string;
  };
  inStock: boolean;
  featured: boolean;
}

export interface Artisan {
  id: number;
  name: string;
  title: string;
  location: string;
  country: string;
  heroImage: string;
  profileImage: string;
  bio: string;
  description: string;
  quote: string;
  stats: {
    icon: string;
    value: string;
    label: string;
  }[];
  works: {
    image: string;
    aspect: string;
  }[];
  techniques: {
    title: string;
    description: string;
    image: string;
  }[];
  certifications: {
    icon: string;
    title: string;
    org: string;
  }[];
  productsCount: number;
  followersCount: number;
}

export interface CartItem {
  product: Product;
  quantity: number;
}

export interface Order {
  id: string;
  date: Date;
  status: 'processing' | 'handcrafting' | 'shipped' | 'delivered';
  items: CartItem[];
  total: number;
  estimatedDelivery: Date;
  artisan?: {
    name: string;
    image: string;
  };
  progress?: number;
}

export interface Story {
  id: number;
  title: string;
  excerpt: string;
  image: string;
  category: string;
  readTime: string;
  featured: boolean;
}
