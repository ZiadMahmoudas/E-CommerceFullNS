// services/cart.service.ts
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, tap } from 'rxjs';
import { API_URL } from '../token/token';

export interface CartItemDto {
  id: number;
  productId: number;
  productName: string;
  price: number;
  oldPrice?: number;
  discountPercentage: number;
  quantity: number;
  subtotal: number;
  imageUrl: string;
  stock: number;
}

export interface CartSummaryDto {
  items: CartItemDto[];
  subtotal: number;
  shippingCost: number;
  total: number;
  itemsCount: number;
}

export interface AddToCartDto {
  productId: number;
  quantity: number;
}

export interface UpdateCartItemDto {
  quantity: number;
}

@Injectable({
  providedIn: 'root'
})
export class CartService {
  private readonly baseURL: string = inject(API_URL);
  private cartSubject = new BehaviorSubject<CartSummaryDto | null>(null);
  public cart$ = this.cartSubject.asObservable();

  constructor(private http: HttpClient) {
    this.loadCart();
  }

  loadCart(): void {
    this.http.get<{ cart: CartSummaryDto }>(`${this.baseURL}Cart`, { withCredentials: true })
      .subscribe({
        next: (response) => this.cartSubject.next(response.cart),
        error: (error) => console.error('Error loading cart:', error)
      });
  }

  getCart(): Observable<{ cart: CartSummaryDto }> {
    return this.http.get<{ cart: CartSummaryDto }>(`${this.baseURL}Cart`, { withCredentials: true })
      .pipe(tap(response => this.cartSubject.next(response.cart)));
  }

  addToCart(dto: AddToCartDto): Observable<{ item: CartItemDto; message: string }> {
    return this.http.post<{ item: CartItemDto; message: string }>(
      `${this.baseURL}Cart`,
      dto,
      { withCredentials: true }
    ).pipe(tap(() => this.loadCart()));
  }

  updateCartItem(itemId: number, dto: UpdateCartItemDto): Observable<{ message: string }> {
    return this.http.put<{ message: string }>(
      `${this.baseURL}Cart/${itemId}`,
      dto,
      { withCredentials: true }
    ).pipe(tap(() => this.loadCart()));
  }

  removeFromCart(itemId: number): Observable<{ message: string }> {
    return this.http.delete<{ message: string }>(
      `${this.baseURL}Cart/${itemId}`,
      { withCredentials: true }
    ).pipe(tap(() => this.loadCart()));
  }

  clearCart(): Observable<{ message: string }> {
    return this.http.delete<{ message: string }>(
      `${this.baseURL}Cart`,
      { withCredentials: true }
    ).pipe(tap(() => this.loadCart()));
  }

  getCartCount(): Observable<{ count: number }> {
    return this.http.get<{ count: number }>(`${this.baseURL}Cart/count`, { withCredentials: true });
  }
}