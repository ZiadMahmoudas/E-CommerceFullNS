// services/wishlist.service.ts
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, tap } from 'rxjs';
import { API_URL } from '../token/token';

export interface WishlistItemDto {
  id: number;
  productId: number;
  productName: string;
  price: number;
  oldPrice?: number;
  discountPercentage: number;
  imageUrl: string;
  addedAt: Date;
}

export interface WishlistSummaryDto {
  items: WishlistItemDto[];
  count: number;
}

export interface AddToWishlistDto {
  productId: number;
}

@Injectable({
  providedIn: 'root'
})
export class WishlistService {
  private readonly baseURL: string = inject(API_URL);
  private wishlistSubject = new BehaviorSubject<WishlistSummaryDto | null>(null);
  public wishlist$ = this.wishlistSubject.asObservable();

  constructor(private http: HttpClient) {
    this.loadWishlist();
  }

  loadWishlist(): void {
    this.http.get<{ wishlist: WishlistSummaryDto }>(`${this.baseURL}Wishlist`, { withCredentials: true })
      .subscribe({
        next: (response) => this.wishlistSubject.next(response.wishlist),
        error: (error) => console.error('Error loading wishlist:', error)
      });
  }

  getWishlist(): Observable<{ wishlist: WishlistSummaryDto }> {
    return this.http.get<{ wishlist: WishlistSummaryDto }>(`${this.baseURL}Wishlist`, { withCredentials: true })
      .pipe(tap(response => this.wishlistSubject.next(response.wishlist)));
  }

  addToWishlist(dto: AddToWishlistDto): Observable<{ message: string }> {
    return this.http.post<{ message: string }>(
      `${this.baseURL}Wishlist`,
      dto,
      { withCredentials: true }
    ).pipe(tap(() => this.loadWishlist()));
  }

  removeFromWishlist(itemId: number): Observable<{ message: string }> {
    return this.http.delete<{ message: string }>(
      `${this.baseURL}Wishlist/${itemId}`,
      { withCredentials: true }
    ).pipe(tap(() => this.loadWishlist()));
  }

  moveAllToCart(): Observable<{ message: string }> {
    return this.http.post<{ message: string }>(
      `${this.baseURL}Wishlist/move-all-to-cart`,
      {},
      { withCredentials: true }
    ).pipe(tap(() => this.loadWishlist()));
  }

  clearWishlist(): Observable<{ message: string }> {
    return this.http.delete<{ message: string }>(
      `${this.baseURL}Wishlist`,
      { withCredentials: true }
    ).pipe(tap(() => this.loadWishlist()));
  }

  checkProductInWishlist(productId: number): Observable<{ isInWishlist: boolean }> {
    return this.http.get<{ isInWishlist: boolean }>(
      `${this.baseURL}Wishlist/check/${productId}`,
      { withCredentials: true }
    );
  }
}