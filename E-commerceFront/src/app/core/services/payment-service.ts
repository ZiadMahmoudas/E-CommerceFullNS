// core/services/payment.service.ts - FIXED VERSION
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../environment/environment.dev';

export interface PaymentIntent {
  clientSecret: string;
  paymentIntentId: string;
  amount: number;
  currency: string;
}

export interface CreatePaymentDto {
  orderId: number;
  method: string;
  amount: number;
  cardToken?: string;
  payPalOrderId?: string;
  phoneNumber?: string;
  otp?: string;
  googlePayToken?:string;
}

export interface PaymentDto {
  id: number;
  orderId: number;
  method: string;
  status: string;
  amount: number;
  currency: string;
  transactionId?: string;
  cardLast4?: string;
  cardBrand?: string;
  createdAt: Date;
  completedAt?: Date;
}

export interface VodafoneCashRequestDto {
  phoneNumber: string;
  amount: number;
  orderId: number;
}

export interface VodafoneCashVerifyDto {
  phoneNumber: string;
  otp: string;
  paymentId: number;
}

// ✅ FIXED: Add missing DTOs
export interface CreatePaymentIntentRequest {
  amount: number;
  currency?: string;
}

@Injectable({
  providedIn: 'root'
})
export class PaymentService {
  private apiUrl = `${environment.apiUrl}payment/`; // ✅ Added trailing slash

  constructor(private http: HttpClient) {}

  // ✅ FIXED: Create Payment Intent - Send proper object
  createStripeIntent(amount: number, currency: string = 'usd'): Observable<any> {
    const request: CreatePaymentIntentRequest = {
      amount: amount,
      currency: currency
    };
    return this.http.post<any>(`${this.apiUrl}intent`, request);
  }

  // ✅ FIXED: Process Payment
  processPayment(dto: CreatePaymentDto): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}`, dto);
  }

  // ✅ Vodafone Cash - Request
  initiateVodafoneCash(dto: VodafoneCashRequestDto): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}vodafone-cash/request`, dto);
  }

  // ✅ Vodafone Cash - Verify
  verifyVodafoneCash(dto: VodafoneCashVerifyDto): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}vodafone-cash/verify`, dto);
  }

  // ✅ Get Payment Methods
  getPaymentMethods(): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}methods`);
  }

  // ✅ Get User Payment Methods
  getUserPaymentMethods(): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}user-methods`);
  }

  // ✅ Get Payment History
  getPaymentHistory(): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}history`);
  }

  // ✅ NEW: Confirm Payment (for PayPal)
  confirmPayment(paymentId: number, paymentIntentId: string): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}${paymentId}/confirm`, {
      paymentIntentId: paymentIntentId
    });
  }
}