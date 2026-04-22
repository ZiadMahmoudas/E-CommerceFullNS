// services/auth.ts
import { inject, Injectable } from '@angular/core';
import { API_URL } from '../token/token';
import { HttpClient } from '@angular/common/http';
import { TokenServices } from '../browser/TokenServices';
import { map, Observable, tap } from 'rxjs';
import { Router } from '@angular/router';

interface AuthResponse {
  message: string;
  accessToken: string;
  user: {
    id: number;
    userName: string;
    email: string;
    role: string;
    profileImageUrl: string;
  };
  data?: any;
}

interface LoginDto {
  email: string;
  password: string;
}

interface RegisterDto {
  userName: string;
  email: string;
  password: string;
  confirmPassword: string;
}

interface GoogleLoginDto {
  googleToken: string;
}

interface ForgotPasswordDto {
  email: string;
}

interface VerifyOtpDto {
  email: string;
  otp: string;
}

interface ResetPasswordDto {
  email: string;
  otp: string;
  newPassword: string;
  confirmPassword: string;
}

interface ChangePasswordDto {
  currentPassword: string;
  newPassword: string;
  confirmPassword: string;
}

interface UpdateProfileDto {
  userName: string;
  email: string;
}

@Injectable({
  providedIn: 'root'
})
export class Auth {
  private readonly baseURL: string = inject(API_URL);
  private router = inject(Router);

  constructor(
    private http: HttpClient, 
    private tokenService: TokenServices
  ) {}

  // ==================== Token Management ====================
  getAccessToken(): string | null {
    return this.tokenService.getAccessToken();
  }

  removeAccessToken(): void {
    this.tokenService.clearAccessToken();
  }

  saveNewTokens(tokens: any): void {
    if (tokens?.accessToken) {
      this.tokenService.setAccessToken(tokens.accessToken);
    } else {
      console.error('Access token is missing');
    }
  }

  // ==================== Authentication ====================
  
  register(data: RegisterDto): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(
      `${this.baseURL}Auth/register`, 
      data,
      { withCredentials: true }
    ).pipe(
      tap((response) => {
        if (response.accessToken) {
          this.tokenService.setAccessToken(response.accessToken);
        }
      })
    );
  }

  login(data: LoginDto): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(
      `${this.baseURL}Auth/login`, 
      data,
      { withCredentials: true }
    ).pipe(
      tap((response) => {
        if (response.accessToken) {
          this.tokenService.setAccessToken(response.accessToken);
        }
      })
    );
  }

  googleLogin(data: GoogleLoginDto): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(
      `${this.baseURL}Auth/google-login`, 
      data,
      { withCredentials: true }
    ).pipe(
      tap((response) => {
        if (response.accessToken) {
          this.tokenService.setAccessToken(response.accessToken);
        }
      })
    );
  }

  logout(): Observable<any> {
    return this.http.post(
      `${this.baseURL}Auth/logout`, 
      {},
      { withCredentials: true }
    ).pipe(
      tap(() => {
        this.tokenService.clearAccessToken();
        this.router.navigate(['/login']);
      })
    );
  }

  // ==================== Password Reset ====================
  
  forgotPassword(data: ForgotPasswordDto): Observable<{ message: string }> {
    return this.http.post<{ message: string }>(
      `${this.baseURL}Auth/forgot-password`, 
      data
    );
  }

  verifyOtp(data: VerifyOtpDto): Observable<{ message: string }> {
    return this.http.post<{ message: string }>(
      `${this.baseURL}Auth/verify-otp`, 
      data
    );
  }

  resetPassword(data: ResetPasswordDto): Observable<{ message: string }> {
    return this.http.post<{ message: string }>(
      `${this.baseURL}Auth/reset-password`, 
      data
    );
  }

  changePassword(data: ChangePasswordDto): Observable<{ message: string }> {
    return this.http.post<{ message: string }>(
      `${this.baseURL}Auth/change-password`, 
      data,
      { withCredentials: true }
    );
  }

  // ==================== Token Refresh ====================
  
  refreshToken(): Observable<{ accessToken: string }> {
    return this.http.post<AuthResponse>(
      `${this.baseURL}Auth/refresh-token`, 
      {},
      { withCredentials: true }
    ).pipe(
      map((res) => {
        const accessToken = res.data?.accessToken || res.accessToken;
        if (!accessToken) {
          throw new Error('Access token not found in refresh response');
        }
        // Save new token
        this.tokenService.setAccessToken(accessToken);
        return { accessToken };
      })
    );
  }

  // ==================== User Profile ====================
  
  getCurrentUser(): Observable<any> {
    return this.http.get<any>(
      `${this.baseURL}Auth/me`,
      { withCredentials: true }
    );
  }

  updateProfile(data: UpdateProfileDto): Observable<any> {
    // Note: You need to create this endpoint in your backend
    return this.http.put<any>(
      `${this.baseURL}Auth/update-profile`, 
      data,
      { withCredentials: true }
    );
  }

  // ==================== Helper Methods ====================
  
  isLoggedIn(): boolean {
    return !!this.getAccessToken();
  }

  getUserFromToken(): any {
    const token = this.getAccessToken();
    if (!token) return null;

    try {
      const payload = JSON.parse(atob(token.split('.')[1]));
      return {
        id: payload.nameid || payload.sub,
        userName: payload.unique_name,
        email: payload.email,
        role: payload.role
      };
    } catch (e) {
      return null;
    }
  }
}