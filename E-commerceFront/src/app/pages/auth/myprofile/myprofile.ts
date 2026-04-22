// myprofile.component.ts
import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { Auth } from '../../../core/services/auth';

interface ProfileData {
  userName: string;
  email: string;
}

interface PasswordChange {
  currentPassword: string;
  newPassword: string;
  confirmPassword: string;
}

@Component({
  selector: 'app-myprofile',
  imports: [CommonModule, FormsModule],
  templateUrl: './myprofile.html',
  styleUrl: './myprofile.scss'
})
export class Myprofile implements OnInit {
  private auth = inject(Auth);
  private toastr = inject(ToastrService);

  profileData: ProfileData = {
    userName: '',
    email: ''
  };

  passwordChange: PasswordChange = {
    currentPassword: '',
    newPassword: '',
    confirmPassword: ''
  };

  isLoadingProfile: boolean = false;
  isLoadingPassword: boolean = false;
  originalProfileData: ProfileData = { userName: '', email: '' };

  ngOnInit(): void {
    this.loadUserProfile();
  }

  loadUserProfile(): void {
    this.isLoadingProfile = true;

    this.auth.getCurrentUser().subscribe({
      next: (user) => {
        this.isLoadingProfile = false;
        this.profileData = {
          userName: user.userName,
          email: user.email
        };
        // Save original data for cancel functionality
        this.originalProfileData = { ...this.profileData };
      },
      error: (error) => {
        this.isLoadingProfile = false;
        this.toastr.error('Failed to load profile');
      }
    });
  }

  saveProfileChanges(): void {
    if (!this.profileData.userName || !this.profileData.email) {
      this.toastr.warning('Please fill in all fields');
      return;
    }

    this.isLoadingProfile = true;

    // Call API to update profile (you'll need to create this endpoint)
    this.auth.updateProfile(this.profileData).subscribe({
      next: (response) => {
        this.isLoadingProfile = false;
        this.toastr.success('Profile updated successfully!');
        this.originalProfileData = { ...this.profileData };
      },
      error: (error) => {
        this.isLoadingProfile = false;
        const errorMsg = error.error?.message || 'Failed to update profile';
        this.toastr.error(errorMsg);
      }
    });
  }
  
  savePasswordChanges(): void {
    if (this.passwordChange.newPassword !== this.passwordChange.confirmPassword) {
      this.toastr.error('New Password and Confirmation must match');
      return;
    }
    
    if (!this.passwordChange.currentPassword) {
      this.toastr.error('Please enter your current password');
      return;
    }

    if (this.passwordChange.newPassword.length < 6) {
      this.toastr.error('New password must be at least 6 characters long');
      return;
    }

    this.isLoadingPassword = true;

    const changePasswordData = {
      currentPassword: this.passwordChange.currentPassword,
      newPassword: this.passwordChange.newPassword,
      confirmPassword: this.passwordChange.confirmPassword
    };

    this.auth.changePassword(changePasswordData).subscribe({
      next: (response) => {
        this.isLoadingPassword = false;
        this.toastr.success('Password changed successfully!');
        
        // Clear password fields
        this.passwordChange = { 
          currentPassword: '', 
          newPassword: '', 
          confirmPassword: '' 
        };
      },
      error: (error) => {
        this.isLoadingPassword = false;
        const errorMsg = error.error?.message || 'Failed to change password';
        this.toastr.error(errorMsg);
      }
    });
  }
  
  cancelChanges(): void {
    // Restore original profile data
    this.profileData = { ...this.originalProfileData };
    
    // Clear password fields
    this.passwordChange = { 
      currentPassword: '', 
      newPassword: '', 
      confirmPassword: '' 
    };

    this.toastr.info('Changes cancelled');
  }
}