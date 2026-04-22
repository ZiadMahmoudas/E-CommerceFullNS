// ============================================
// 1. REGISTER COMPONENT - FIXED ERROR HANDLING
// ============================================
import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { Auth } from '../../../core/services/auth';

declare const google: any;

@Component({
  selector: 'app-register',
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './register.html',
  styleUrl: './register.scss'
})
export class Register {
 private auth = inject(Auth);
  private router = inject(Router);
  private toastr = inject(ToastrService);
  private cdr = inject(ChangeDetectorRef);

  registerData = {
    userName: '',
    email: '',
    password: '',
    confirmPassword: ''
  };

  validation = {
    userName: { touched: false, valid: true, message: '' },
    email: { touched: false, valid: true, message: '' },
    password: { touched: false, valid: true, message: '' },
    confirmPassword: { touched: false, valid: true, message: '' }
  };

  isLoading: boolean = false;

  constructor() {
    this.loadGoogleSignIn();
  }

  loadGoogleSignIn(): void {
    if (typeof google !== 'undefined') {
      this.initializeGoogleSignIn();
    } else {
      const script = document.createElement('script');
      script.src = 'https://accounts.google.com/gsi/client';
      script.async = true;
      script.defer = true;
      script.onload = () => this.initializeGoogleSignIn();
      document.head.appendChild(script);
    }
  }

  initializeGoogleSignIn(): void {
    setTimeout(() => {
      if (typeof google !== 'undefined' && google.accounts) {
        google.accounts.id.initialize({
          client_id: '759637477623-qaht3fpgvspumsgrs7s55dq6c44om6l5.apps.googleusercontent.com',
          callback: (response: any) => this.handleGoogleSignIn(response)
        });

        const buttonDiv = document.getElementById('google-signin-btn');
        if (buttonDiv) {
          google.accounts.id.renderButton(buttonDiv, { 
            theme: 'outline', 
            size: 'large', 
            width: 350 
          });
        }
      }
    }, 100);
  }

  handleGoogleSignIn(response: any): void {
    if (!response.credential) {
      this.toastr.error('❌ Google sign-in failed');
      return;
    }

    this.isLoading = true;

    this.auth.googleLogin({ googleToken: response.credential }).subscribe({
      next: (res) => {
        this.isLoading = false;
        this.toastr.success('✅ Welcome! Registration successful');
        this.router.navigate(['/']);
      },
      error: (error) => {
        this.isLoading = false;
        this.handleError(error);
      }
    });
  }

  // ==================== VALIDATION METHODS ====================
  validateUserName(): void {
    this.validation.userName.touched = true;
    const userName = this.registerData.userName.trim();

    if (!userName) {
      this.validation.userName.valid = false;
      this.validation.userName.message = 'Username is required';
    } else if (userName.length < 3) {
      this.validation.userName.valid = false;
      this.validation.userName.message = 'Username must be at least 3 characters';
    } else if (userName.length > 30) {
      this.validation.userName.valid = false;
      this.validation.userName.message = 'Username must be less than 30 characters';
    } else if (!/^[a-zA-Z0-9_]+$/.test(userName)) {
      this.validation.userName.valid = false;
      this.validation.userName.message = 'Only letters, numbers, and underscores allowed';
    } else {
      this.validation.userName.valid = true;
      this.validation.userName.message = '';
    }
  }

  validateEmail(): void {
    this.validation.email.touched = true;
    const email = this.registerData.email.trim();
    const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

    if (!email) {
      this.validation.email.valid = false;
      this.validation.email.message = 'Email is required';
    } else if (!emailRegex.test(email)) {
      this.validation.email.valid = false;
      this.validation.email.message = 'Please enter a valid email address';
    } else {
      this.validation.email.valid = true;
      this.validation.email.message = '';
    }
  }

  validatePassword(): void {
    this.validation.password.touched = true;
    const password = this.registerData.password;

    if (!password) {
      this.validation.password.valid = false;
      this.validation.password.message = 'Password is required';
    } else if (password.length < 6) {
      this.validation.password.valid = false;
      this.validation.password.message = 'Password must be at least 6 characters';
    } else {
      this.validation.password.valid = true;
      this.validation.password.message = '';
    }

    if (this.validation.confirmPassword.touched) {
      this.validateConfirmPassword();
    }
  }

  validateConfirmPassword(): void {
    this.validation.confirmPassword.touched = true;
    const password = this.registerData.password;
    const confirmPassword = this.registerData.confirmPassword;

    if (!confirmPassword) {
      this.validation.confirmPassword.valid = false;
      this.validation.confirmPassword.message = 'Please confirm your password';
    } else if (password !== confirmPassword) {
      this.validation.confirmPassword.valid = false;
      this.validation.confirmPassword.message = 'Passwords do not match';
    } else {
      this.validation.confirmPassword.valid = true;
      this.validation.confirmPassword.message = '';
    }
  }

  isFormValid(): boolean {
    this.validateUserName();
    this.validateEmail();
    this.validatePassword();
    this.validateConfirmPassword();

    return this.validation.userName.valid &&
           this.validation.email.valid &&
           this.validation.password.valid &&
           this.validation.confirmPassword.valid;
  }

  getPasswordStrength(): string {
    const password = this.registerData.password;
    if (!password) return '';
    
    let strength = 0;
    if (password.length >= 6) strength++;
    if (password.length >= 8) strength++;
    if (/[A-Z]/.test(password)) strength++;
    if (/[a-z]/.test(password)) strength++;
    if (/[0-9]/.test(password)) strength++;
    if (/[^A-Za-z0-9]/.test(password)) strength++;

    if (strength <= 2) return 'weak';
    if (strength <= 4) return 'medium';
    return 'strong';
  }

  onCreateAccountSubmit(): void {
    if (!this.isFormValid()) {
      this.toastr.warning('⚠️ Please fix all validation errors');
      return;
    }

    this.isLoading = true;

    this.auth.register(this.registerData).subscribe({
      next: (response) => {
        this.isLoading = false;
        this.toastr.success('✅ Account created successfully!');
        setTimeout(() => {
          this.router.navigate(['/']);
        }, 500);
      },
      error: (error) => {
        this.isLoading = false;
        this.handleError(error);
        this.cdr.detectChanges();
      }
    });
  }

  // ==================== ERROR HANDLING ====================
  private handleError(error: any): void {
    console.log('🔍 Full Error:', error);
    console.log('🔍 Status:', error.status);
    console.log('🔍 Error Body:', error.error);

    const errorMessage = 
      error.error?.message || 
      error.error?.Message ||
      error.error?.title ||
      error.error ||
      error.message || 
      '';

    const errorString = JSON.stringify(errorMessage).toLowerCase();
    const statusCode = error.status;

    // Check for validation errors object
    if (error.error?.errors) {
      const validationErrors = error.error.errors;
      
      // Email validation errors
      if (validationErrors.Email || validationErrors.email) {
        const emailError = validationErrors.Email?.[0] || validationErrors.email?.[0];
        this.toastr.error(`❌ ${emailError}`);
        this.validation.email.valid = false;
        this.validation.email.message = emailError;
        return;
      }
      
      // Username validation errors
      if (validationErrors.UserName || validationErrors.userName) {
        const userNameError = validationErrors.UserName?.[0] || validationErrors.userName?.[0];
        this.toastr.error(`❌ ${userNameError}`);
        this.validation.userName.valid = false;
        this.validation.userName.message = userNameError;
        return;
      }
      
      // Password validation errors
      if (validationErrors.Password || validationErrors.password) {
        const passwordError = validationErrors.Password?.[0] || validationErrors.password?.[0];
        this.toastr.error(`❌ ${passwordError}`);
        this.validation.password.valid = false;
        this.validation.password.message = passwordError;
        return;
      }
    }

    // Status code based handling
    if (statusCode === 400 || statusCode === 409) {
      if (errorString.includes('email') && 
          (errorString.includes('already') || errorString.includes('exists') || errorString.includes('taken') || errorString.includes('duplicate'))) {
        this.toastr.error('❌ This email is already registered');
        this.validation.email.valid = false;
        this.validation.email.message = 'This email is already registered';
        return;
      }

      if (errorString.includes('username') && 
          (errorString.includes('already') || errorString.includes('exists') || errorString.includes('taken') || errorString.includes('duplicate'))) {
        this.toastr.error('❌ This username is already taken');
        this.validation.userName.valid = false;
        this.validation.userName.message = 'This username is already taken';
        return;
      }
    }

    // Generic error
    if (typeof errorMessage === 'string' && errorMessage) {
      this.toastr.error(`❌ ${errorMessage}`);
    } else {
      this.toastr.error('❌ Registration failed. Please try again.');
    }
  }
}

