// services/coupon.service.ts - COMPLETE FIXED VERSION
import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Observable, catchError, throwError } from 'rxjs';
import { API_URL } from '../token/token';

// ==================== ENUMS ====================
export enum DiscountType {
    Percentage = 0,    // 0
    FixedAmount = 1,   // 1  
    FreeShipping = 2   // 2
}

export enum CouponStatus {
  Active = 1,
  Expired = 2,
  Disabled = 3
}

// ==================== DTOs ====================
export interface CouponDto {
  id: number;
  code: string;
  description: string;
  discountType: number; // ✅ رقم بدلاً من string
  discountTypeLabel: string;
  discountValue: number;
  minimumOrderAmount?: number;
  maxDiscountAmount?: number;
  usageLimit?: number;
  timesUsed: number;
  startDate: Date;
  endDate?: Date;
  status: number; // ✅ رقم بدلاً من string
  statusLabel: string;
  productIds: number[];
  categoryIds: number[];
}

export interface CreateCouponDto {
  code: string;
  description: string;
  discountType: number;
  discountValue: number;
  minimumOrderAmount?: number;
  maxDiscountAmount?: number;
  usageLimit?: number;
  startDate: Date;
  endDate?: Date;
  productIds: number[];
  categoryIds: number[];
  sendToEmails: string[];
}

// ✅ DTO جديد للـ Update
export interface UpdateCouponDto {
  id: number;
  code: string;
  description: string;
  discountType: number;
  discountValue: number;
  minimumOrderAmount?: number;
  maxDiscountAmount?: number;
  usageLimit?: number;
  startDate: Date;
  endDate?: Date;
  status: number;
  productIds: number[];
  categoryIds: number[];
}

export interface ValidateCouponDto {
  code: string;
  orderAmount: number;
  productIds: number[];
}

export interface CouponValidationResultDto {
  isValid: boolean;
  message: string;
  discountAmount: number;
  finalAmount: number;
  isFreeShipping: boolean;
}

export interface SendCouponEmailDto {
  couponCode: string;
  emails: string[];
}

@Injectable({
  providedIn: 'root'
})
export class CouponService {
  private readonly baseURL: string = inject(API_URL);

  constructor(private http: HttpClient) {}

  // ==================== CRUD Operations ====================
  getAllCoupons(): Observable<{ coupons: CouponDto[]; message?: string }> {
    return this.http.get<{ coupons: CouponDto[]; message?: string }>(
      `${this.baseURL}Coupon`,
      { withCredentials: true }
    ).pipe(
      catchError(this.handleError)
    );
  }

  getCouponById(id: number): Observable<{ coupon: CouponDto; message?: string }> {
    return this.http.get<{ coupon: CouponDto; message?: string }>(
      `${this.baseURL}Coupon/${id}`,
      { withCredentials: true }
    ).pipe(
      catchError(this.handleError)
    );
  }

  createCoupon(dto: CreateCouponDto): Observable<any> {
    const url = `${this.baseURL}Coupon`;
    
    console.log('🔄 CouponService: Creating coupon with data:', dto);
    
    const payload = this.transformPayloadForBackend(dto);
    
    console.log('📤 Final payload to backend:', JSON.stringify(payload, null, 2));

    return this.http.post<any>(
      url,
      payload,
      { 
        withCredentials: true,
        headers: { 'Content-Type': 'application/json' }
      }
    ).pipe(
      catchError(this.handleError)
    );
  }

  // ✅ Update Coupon
  updateCoupon(id: number, dto: UpdateCouponDto): Observable<{ message: string }> {
    const url = `${this.baseURL}Coupon/${id}`;
    
    console.log('🔄 CouponService: Updating coupon:', dto);
    
    const payload = this.transformUpdatePayloadForBackend(dto);
    
    console.log('📤 Update payload:', JSON.stringify(payload, null, 2));

    return this.http.put<{ message: string }>(
      url,
      payload,
      { 
        withCredentials: true,
        headers: { 'Content-Type': 'application/json' }
      }
    ).pipe(
      catchError(this.handleError)
    );
  }

  deleteCoupon(id: number): Observable<{ message: string }> {
    return this.http.delete<{ message: string }>(
      `${this.baseURL}Coupon/${id}`,
      { withCredentials: true }
    ).pipe(
      catchError(this.handleError)
    );
  }

  // ==================== Validation ====================
  validateCoupon(dto: ValidateCouponDto): Observable<{ 
    result: CouponValidationResultDto; 
    message: string 
  }> {
    return this.http.post<{ result: CouponValidationResultDto; message: string }>(
      `${this.baseURL}Coupon/validate`,
      dto,
      { withCredentials: true }
    ).pipe(
      catchError(this.handleError)
    );
  }

  // ==================== Email ====================
  sendCouponToEmails(dto: SendCouponEmailDto): Observable<{ message: string }> {
    return this.http.post<{ message: string }>(
      `${this.baseURL}Coupon/send-emails`,
      dto,
      { withCredentials: true }
    ).pipe(
      catchError(this.handleError)
    );
  }

  // ==================== Helper Methods ====================
  private transformPayloadForBackend(dto: CreateCouponDto): any {
    return {
      code: dto.code?.trim() || '',
      description: dto.description?.trim() || '',
      discountType: Number(dto.discountType), // ✅ تأكد أنه رقم
      discountValue: Number(dto.discountValue) || 0,
      minimumOrderAmount: dto.minimumOrderAmount ? Number(dto.minimumOrderAmount) : null,
      maxDiscountAmount: dto.maxDiscountAmount ? Number(dto.maxDiscountAmount) : null,
      usageLimit: dto.usageLimit ? Number(dto.usageLimit) : null,
      startDate: this.formatDateForBackend(dto.startDate),
      endDate: dto.endDate ? this.formatDateForBackend(dto.endDate) : null,
      productIds: dto.productIds || [],
      categoryIds: dto.categoryIds || [],
      sendToEmails: dto.sendToEmails || []
    };
  }

  private transformUpdatePayloadForBackend(dto: UpdateCouponDto): any {
    return {
      id: dto.id,
      code: dto.code?.trim() || '',
      description: dto.description?.trim() || '',
      discountType: Number(dto.discountType),
      discountValue: Number(dto.discountValue) || 0,
      minimumOrderAmount: dto.minimumOrderAmount ? Number(dto.minimumOrderAmount) : null,
      maxDiscountAmount: dto.maxDiscountAmount ? Number(dto.maxDiscountAmount) : null,
      usageLimit: dto.usageLimit ? Number(dto.usageLimit) : null,
      startDate: this.formatDateForBackend(dto.startDate),
      endDate: dto.endDate ? this.formatDateForBackend(dto.endDate) : null,
      status: Number(dto.status),
      productIds: dto.productIds || [],
      categoryIds: dto.categoryIds || []
    };
  }

  private formatDateForBackend(date: any): string {
    if (!date) return '';
    
    if (date instanceof Date) {
      return date.toISOString();
    }
    
    return new Date(date).toISOString();
  }

  private handleError(error: HttpErrorResponse) {
    console.error('❌ HTTP Error:', error);
    return throwError(() => error);
  }

  getDiscountTypeLabel(type: number): string {
    switch(type) {
      case 1: return 'Percentage (%)';
      case 2: return 'Fixed Amount ($)';
      case 3: return 'Free Shipping';
      default: return 'Unknown';
    }
  }

  getStatusLabel(status: number): string {
    switch(status) {
      case 1: return 'Active';
      case 2: return 'Expired';
      case 3: return 'Disabled';
      default: return 'Unknown';
    }
  }
}