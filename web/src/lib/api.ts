const isServer = typeof window === 'undefined';
const API_BASE = isServer ? `${process.env.API_URL ?? 'http://localhost:5000'}/api` : '/api';

export class ApiError extends Error {
  status: number;
  constructor(status: number) {
    super(`API error: ${status}`);
    this.status = status;
  }
}

export async function fetchApi<T>(path: string, cookie?: string | null): Promise<T> {
  const res = await fetch(`${API_BASE}${path}`, { headers: cookie ? { cookie } : {} });
  if (!res.ok) throw new ApiError(res.status);
  return res.json();
}

export interface User {
  email: string;
  isAdmin: boolean;
}

export interface Product {
  id: number;
  name: string;
  slug: string;
  description: string;
  price: number;
  compareAtPrice: number | null;
  imageUrl: string;
  imageAlt?: string;
  isFeatured: boolean;
  inStock: boolean;
  stockCount?: number;
  rating: number;
  reviewCount: number;
  categoryName: string;
  categorySlug: string;
  tags: string;
  reviews?: Review[];
}

export interface Review {
  id: number;
  author: string;
  content: string;
  rating: number;
  createdAt: string;
}

export interface Category {
  id: number;
  name: string;
  slug: string;
  description: string;
  icon: string;
  productCount: number;
}

export interface PaginatedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

export interface CartResponse {
  cartId: string;
  items: CartItem[];
  total: number;
  count: number;
}

export interface CartItem {
  productId: number;
  name: string;
  price: number;
  imageUrl: string;
  quantity: number;
}

export async function getProducts(params?: Record<string, string>): Promise<PaginatedResult<Product>> {
  const query = params ? '?' + new URLSearchParams(params).toString() : '';
  return fetchApi(`/products${query}`);
}

export async function getFeaturedProducts(): Promise<Product[]> {
  return fetchApi('/products/featured');
}

export async function getProduct(slug: string): Promise<Product> {
  return fetchApi(`/products/${slug}`);
}

export async function getCategories(): Promise<Category[]> {
  return fetchApi('/categories');
}

export async function getCategory(slug: string): Promise<Category> {
  return fetchApi(`/categories/${slug}`);
}
