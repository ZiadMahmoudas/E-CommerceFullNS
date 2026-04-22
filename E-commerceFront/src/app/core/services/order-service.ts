// src/app/core/services/order.service.ts - COMPLETE
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_URL } from '../token/token';

export interface CreateOrderDto {
  firstName: string;
  lastName: string;
  email: string;
  phoneNumber: string;
  streetAddress: string;
  apartment?: string;
  city: string;
  state?: string;
  zipCode?: string;
  country: string;
  paymentMethod: string;
  cardLastFourDigits?: string;
  vodafoneNumber?: string;
  promoCode?: string;
  notes?: string;
  paymentTransactionId?: string; // ✅ ADD THIS
}

export interface OrderDto {
  id: number;
  orderNumber: string;
  firstName: string;
  lastName: string;
  email: string;
  phoneNumber: string;
  streetAddress: string;
  apartment?: string;
  city: string;
  country: string;
  subtotal: number;
  shippingCost: number;
  discountAmount: number;
  totalAmount: number;
  paymentMethod: string;
  paymentStatus: string;
  status: string;
  orderDate: Date;
  trackingNumber?: string;
  items: OrderItemDto[];
}

export interface OrderItemDto {
  id: number;
  productId: number;
  productName: string;
  price: number;
  quantity: number;
  subtotal: number;
}

export interface UpdateOrderStatusDto {
  status: string;
  trackingNumber?: string;
  notes?: string;
}

@Injectable({
  providedIn: 'root'
})
export class OrderService {
  private readonly baseURL: string = inject(API_URL);

  constructor(private http: HttpClient) {}

  // ✅ Create Order
  createOrder(dto: CreateOrderDto): Observable<{ order: OrderDto; message: string }> {
    return this.http.post<{ order: OrderDto; message: string }>(
      `${this.baseURL}Order`,
      dto,
      { withCredentials: true }
    );
  }

  // ✅ Get User Orders
  getUserOrders(): Observable<{ orders: OrderDto[]; message: string }> {
    return this.http.get<{ orders: OrderDto[]; message: string }>(
      `${this.baseURL}Order`,
      { withCredentials: true }
    );
  }

  // ✅ Get Order By ID
  getOrderById(id: number): Observable<{ order: OrderDto; message: string }> {
    return this.http.get<{ order: OrderDto; message: string }>(
      `${this.baseURL}Order/${id}`,
      { withCredentials: true }
    );
  }

  // ✅ Update Order Status (Admin Only)
  updateOrderStatus(id: number, dto: UpdateOrderStatusDto): Observable<{ message: string }> {
    return this.http.put<{ message: string }>(
      `${this.baseURL}Order/${id}/status`,
      dto,
      { withCredentials: true }
    );
  }

  // ✅ Cancel Order
  cancelOrder(id: number): Observable<{ message: string }> {
    return this.http.post<{ message: string }>(
      `${this.baseURL}Order/${id}/cancel`,
      {},
      { withCredentials: true }
    );
  }

  // ✅ Get All Orders (Admin Only)
  getAllOrders(): Observable<{ orders: OrderDto[]; message: string }> {
    return this.http.get<{ orders: OrderDto[]; message: string }>(
      `${this.baseURL}Order/all`,
      { withCredentials: true }
    );
  }
}