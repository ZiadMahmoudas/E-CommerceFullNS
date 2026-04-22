// login.component.ts - FIXED VERSION
import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, inject, OnInit, AfterViewInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { Auth } from '../../../core/services/auth';

@Component({
  selector: 'app-login',
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './login.html',
  styleUrl: './login.scss',
})
export class Login {
  private auth = inject(Auth);
  private router = inject(Router);
  private toastr = inject(ToastrService);
  private cdr = inject(ChangeDetectorRef);
  
  loginData = {
    email: '',
    password: '',
  };

  isPopupOpen: boolean = false;
  step: number = 1;
  resetEmail: string = '';
  otpCode: string = '';
  newPassword = {
    password: '',
    confirmPassword: '',
  };

  isLoading: boolean = false;



  onLoginSubmit(): void {
    if (!this.loginData.email || !this.loginData.password) {
      this.toastr.warning('Please enter email and password');
      return;
    }

    this.isLoading = true;

    this.auth.login(this.loginData).subscribe({
      next: (response) => {
        this.isLoading = false;
        this.toastr.success('Login Successful!');
        
        // ✅ استخدام setTimeout لتجنب الـ error
        setTimeout(() => {
          this.router.navigate(['/']);
        }, 0);
      },
      error: (error) => {
        this.isLoading = false;
        this.toastr.error(error.error?.message || 'Login failed. Please try again.');
        // ✅ لا حاجة لـ detectChanges هنا
      }
    });
  }

  openForgotPasswordPopup(): void {
    this.isPopupOpen = true;
    this.step = 1;
    this.resetEmail = '';
    this.otpCode = '';
    this.newPassword = { password: '', confirmPassword: '' };
  }

  closePopup(): void {
    this.isPopupOpen = false;
    this.step = 1;
  }

  // ✅ Step 1: Send OTP to Email - FIXED
  submitEmailForReset(): void {
    if (!this.resetEmail || !this.resetEmail.includes('@')) {
      this.toastr.warning('Please enter a valid email address');
      return;
    }

    this.isLoading = true;

    this.auth.forgotPassword({ email: this.resetEmail }).subscribe({
      next: (response) => {
        this.isLoading = false;
        this.toastr.success('OTP sent! Check your email');
        
        // ✅ استخدام setTimeout لتجنب الـ error
        setTimeout(() => {
          this.step = 2;
        }, 0);
      },
      error: (error) => {
        this.isLoading = false;
        const errorMsg = error.error?.message || 'Failed to send OTP';
        this.toastr.error(errorMsg);
      }
    });
  }

  // ✅ Step 2: Verify OTP - FIXED
  verifyOtp(): void {
    if (!this.otpCode || this.otpCode.length !== 6) {
      this.toastr.warning('Please enter a valid 6-digit OTP');
      return;
    }

    this.isLoading = true;
    
    this.auth.verifyOtp({ email: this.resetEmail, otp: this.otpCode }).subscribe({
      next: (response) => {
        this.isLoading = false;
        this.toastr.success('OTP verified!');
        
        // ✅ استخدام setTimeout لتجنب الـ error
        setTimeout(() => {
          this.step = 3;
        }, 0);
      },
      error: (error) => {
        this.isLoading = false;
        const errorMsg = error.error?.message || 'Invalid or expired OTP';
        this.toastr.error(errorMsg);
      }
    });
  }

  // ✅ Step 3: Set New Password - FIXED
  submitNewPassword(): void {
    const { password, confirmPassword } = this.newPassword;

    if (!password || !confirmPassword) {
      this.toastr.warning('Please fill in all password fields');
      return;
    }

    if (password !== confirmPassword) {
      this.toastr.error('Passwords do not match');
      return;
    }

    if (password.length < 6) {
      this.toastr.warning('Password must be at least 6 characters');
      return;
    }

    this.isLoading = true;

    const resetData = {
      email: this.resetEmail,
      otp: this.otpCode,
      newPassword: password,
      confirmPassword: confirmPassword
    };

    this.auth.resetPassword(resetData).subscribe({
      next: (response) => {
        this.isLoading = false;
        this.toastr.success('Password reset successful!');
        
        // ✅ استخدام setTimeout لتجنب الـ error
        setTimeout(() => {
          this.closePopup();
          this.loginData.email = this.resetEmail;
        }, 0);
      },
      error: (error) => {
        this.isLoading = false;
        const errorMsg = error.error?.message || 'Failed to reset password';
        this.toastr.error(errorMsg);
      }
    });
  }

  // ✅ Go back to previous step - FIXED
  goToPreviousStep(): void {
    if (this.step > 1) {
      // ✅ استخدام setTimeout لتجنب الـ error
      setTimeout(() => {
        this.step--;
      }, 0);
    }
  }

  // ✅ Resend OTP - FIXED
  resendOtp(): void {
    this.submitEmailForReset();
  }
}