// services/product.service.ts - FIXED VERSION
import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_URL } from '../token/token';

// Interfaces
export interface ProductDto {
  id: number;
  name: string;
  description: string;
  price: number;
  oldPrice?: number;
  discountPercentage: number;
  stock: number;
  imageUrl: string;
  rating: number;
  reviewsCount: number;
  isFeatured: boolean;
  isBestSeller: boolean;
  isFlashSale: boolean;
  isNewArrival: boolean;
  isActive: boolean;
  categoryId: number;
  categoryName: string;
  images: ProductImageDto[];
  features: ProductFeatureDto[];
}

export interface ProductImageDto {
  id: number;
  imageUrl: string;  // ✅ Note: it's imageUrl not url
  isPrimary: boolean;
  displayOrder: number;
}

export interface ProductFeatureDto {
  id: number;
  featureName: string;
  featureValue: string;
  displayOrder: number;
}

export interface CreateProductDto {
  name: string;
  description: string;
  price: number;
  oldPrice?: number;
  discountPercentage: number;
  stock: number;
  categoryId: number;
  isFeatured: boolean;
  isBestSeller: boolean;
  isFlashSale: boolean;
  isNewArrival: boolean;
  features: CreateProductFeatureDto[];
}

export interface CreateProductFeatureDto {
  featureName: string;
  featureValue: string;
  displayOrder: number;
}

export interface UpdateProductDto extends CreateProductDto {
  id: number;
  isActive: boolean;
}

export interface ProductFilterDto {
  categoryIds?: number[];
  minPrice?: number;
  maxPrice?: number;
  isBestSeller?: boolean;
  isFlashSale?: boolean;
  isFeatured?: boolean;
  isNewArrival?: boolean;
  searchTerm?: string;
  pageNumber: number;
  pageSize: number;
}

export interface CategoryDto {
  id: number;
  name: string;
  iconClass: string;
  description: string;
  isActive: boolean;
  productsCount: number;
}

export interface CreateCategoryDto {
  name: string;
  iconClass: string;
  description: string;
}

export interface UpdateCategoryDto extends CreateCategoryDto {
  id: number;
  isActive: boolean;
}

@Injectable({
  providedIn: 'root'
})
export class ProductService {
  private readonly baseURL: string = inject(API_URL);

  constructor(private http: HttpClient) {}

  // ==================== Products ====================
  
  getAllProducts(): Observable<{ products: ProductDto[] }> {
    return this.http.get<{ products: ProductDto[] }>(
      `${this.baseURL}Products`,
      { withCredentials: true }
    );
  }

  getProductById(id: number): Observable<{ product: ProductDto }> {
    return this.http.get<{ product: ProductDto }>(
      `${this.baseURL}Products/${id}`,
      { withCredentials: true }
    );
  }

  getFilteredProducts(filter: ProductFilterDto): Observable<{ products: ProductDto[]; count: number }> {
    return this.http.post<{ products: ProductDto[]; count: number }>(
      `${this.baseURL}Products/filter`,
      filter,
      { withCredentials: true }
    );
  }

  getBestSellers(count: number = 10): Observable<{ products: ProductDto[] }> {
    return this.http.get<{ products: ProductDto[] }>(
      `${this.baseURL}Products/best-sellers?count=${count}`,
      { withCredentials: true }
    );
  }

  getFlashSales(count: number = 10): Observable<{ products: ProductDto[] }> {
    return this.http.get<{ products: ProductDto[] }>(
      `${this.baseURL}Products/flash-sales?count=${count}`,
      { withCredentials: true }
    );
  }

  getFeaturedProducts(count: number = 10): Observable<{ products: ProductDto[] }> {
    return this.http.get<{ products: ProductDto[] }>(
      `${this.baseURL}Products/featured?count=${count}`,
      { withCredentials: true }
    );
  }

  getNewArrivals(count: number = 10): Observable<{ products: ProductDto[] }> {
    return this.http.get<{ products: ProductDto[] }>(
      `${this.baseURL}Products/new-arrivals?count=${count}`,
      { withCredentials: true }
    );
  }

  // ==================== Admin Only ====================
  
  createProduct(dto: CreateProductDto): Observable<{ product: ProductDto }> {
    return this.http.post<{ product: ProductDto }>(
      `${this.baseURL}Products`,
      dto,
      { withCredentials: true }
    );
  }

  updateProduct(id: number, dto: UpdateProductDto): Observable<{ message: string }> {
    return this.http.put<{ message: string }>(
      `${this.baseURL}Products/${id}`,
      dto,
      { withCredentials: true }
    );
  }

  deleteProduct(id: number): Observable<{ message: string }> {
    return this.http.delete<{ message: string }>(
      `${this.baseURL}Products/${id}`,
      { withCredentials: true }
    );
  }

  // ==================== Image Management ====================
  
  // ✅ Upload single image
  uploadProductImage(productId: number, file: File, isPrimary: boolean = false): Observable<{ message: string }> {
    const formData = new FormData();
    formData.append('file', file);

    return this.http.post<{ message: string }>(
      `${this.baseURL}Products/${productId}/images?isPrimary=${isPrimary}`,
      formData,
      { withCredentials: true }
    );
  }

  // ✅ NEW: Upload multiple images at once
  uploadMultipleProductImages(
    productId: number, 
    files: File[], 
    primaryIndex: number = 0
  ): Observable<{ message: string; images: ProductImageDto[] }> {
    const formData = new FormData();
    
    // Add all files to FormData
    files.forEach((file, index) => {
      formData.append('files', file);
    });
    
    // Add primaryIndex as query parameter
    return this.http.post<{ message: string; images: ProductImageDto[] }>(
      `${this.baseURL}Products/${productId}/images/batch?primaryIndex=${primaryIndex}`,
      formData,
      { withCredentials: true }
    );
  }

  // ✅ NEW: Set existing image as primary
  setImageAsPrimary(imageId: number): Observable<{ message: string }> {
    return this.http.put<{ message: string }>(
      `${this.baseURL}Products/images/${imageId}/set-primary`,
      {},
      { withCredentials: true }
    );
  }

  // ✅ Delete image by ID
  deleteProductImage(imageId: number): Observable<{ message: string }> {
    return this.http.delete<{ message: string }>(
      `${this.baseURL}Products/images/${imageId}`,
      { withCredentials: true }
    );
  }

  // ==================== Categories ====================
  
  getAllCategories(): Observable<{ categories: CategoryDto[] }> {
    return this.http.get<{ categories: CategoryDto[] }>(
      `${this.baseURL}Categories`,
      { withCredentials: true }
    );
  }

  getCategoryById(id: number): Observable<{ category: CategoryDto }> {
    return this.http.get<{ category: CategoryDto }>(
      `${this.baseURL}Categories/${id}`,
      { withCredentials: true }
    );
  }

  // Admin Only
  createCategory(dto: CreateCategoryDto): Observable<{ category: CategoryDto }> {
    return this.http.post<{ category: CategoryDto }>(
      `${this.baseURL}Categories`,
      dto,
      { withCredentials: true }
    );
  }

  updateCategory(id: number, dto: UpdateCategoryDto): Observable<{ message: string }> {
    return this.http.put<{ message: string }>(
      `${this.baseURL}Categories/${id}`,
      dto,
      { withCredentials: true }
    );
  }

  deleteCategory(id: number): Observable<{ message: string }> {
    return this.http.delete<{ message: string }>(
      `${this.baseURL}Categories/${id}`,
      { withCredentials: true }
    );
  }

  
}