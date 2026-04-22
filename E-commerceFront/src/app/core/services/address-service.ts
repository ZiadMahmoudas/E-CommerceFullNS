// services/address.service.ts
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_URL } from '../token/token';

export interface Address {
  id: number;
  firstName: string;
  lastName: string;
  email: string;
  phoneNumber: string;
  streetAddress: string;
  apartment?: string;
  city: string;
  state?: string;
  zipCode?: any;
  country: string;
  isDefault: boolean;
  createdAt: string;
}

export interface CreateAddressDto {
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
  isDefault: boolean;
}

export interface UpdateAddressDto {
  id: number;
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
  isDefault: boolean;
}

@Injectable({
  providedIn: 'root'
})
export class AddressService {
  private readonly baseURL: string = inject(API_URL);

  constructor(private http: HttpClient) {}

  getUserAddresses(): Observable<{ addresses: Address[] }> {
    return this.http.get<{ addresses: Address[] }>(
      `${this.baseURL}Address`,
      { withCredentials: true }
    );
  }

  getAddress(id: number): Observable<{ address: Address }> {
    return this.http.get<{ address: Address }>(
      `${this.baseURL}Address/${id}`,
      { withCredentials: true }
    );
  }

  getDefaultAddress(): Observable<{ address: Address }> {
    return this.http.get<{ address: Address }>(
      `${this.baseURL}Address/default`,
      { withCredentials: true }
    );
  }

  createAddress(dto: CreateAddressDto): Observable<{ address: Address; message: string }> {
    return this.http.post<{ address: Address; message: string }>(
      `${this.baseURL}Address`,
      dto,
      { withCredentials: true }
    );
  }

  updateAddress(dto: UpdateAddressDto): Observable<{ address: Address; message: string }> {
    return this.http.put<{ address: Address; message: string }>(
      `${this.baseURL}Address`,
      dto,
      { withCredentials: true }
    );
  }

  deleteAddress(id: number): Observable<{ message: string }> {
    return this.http.delete<{ message: string }>(
      `${this.baseURL}Address/${id}`,
      { withCredentials: true }
    );
  }

  setDefaultAddress(id: number): Observable<{ message: string }> {
    return this.http.patch<{ message: string }>(
      `${this.baseURL}Address/${id}/set-default`,
      {},
      { withCredentials: true }
    );
  }
}