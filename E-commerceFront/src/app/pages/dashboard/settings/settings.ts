import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { ToastrService } from 'ngx-toastr';

interface StoreSettings {
  storeName: string;
  storeEmail: string;
  storePhone: string;
  storeAddress: string;
  currency: string;
  taxRate: number;
  shippingCost: number;
  freeShippingThreshold: number;
  metaTitle: string;
  metaDescription: string;
  allowGuestCheckout: boolean;
  enableReviews: boolean;
  enableWishlist: boolean;
  maintenanceMode: boolean;
}
@Component({
  selector: 'app-settings',
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  templateUrl: './settings.html',
  styleUrl: './settings.scss'
})
export class Settings {
 private fb = inject(FormBuilder);
  private toastr = inject(ToastrService);

  isSidebarOpen = true;
  activeTab = 'general';
  isSaving = false;
  
  settingsForm!: FormGroup;

  ngOnInit(): void {
    this.initForm();
    this.loadSettings();
  }

  initForm(): void {
    this.settingsForm = this.fb.group({
      storeName: ['My E-Commerce Store', Validators.required],
      storeEmail: ['info@store.com', [Validators.required, Validators.email]],
      storePhone: ['+20 123 456 7890', Validators.required],
      storeAddress: ['123 Main Street, Cairo, Egypt'],
      currency: ['USD', Validators.required],
      taxRate: [14, [Validators.required, Validators.min(0), Validators.max(100)]],
      shippingCost: [10, [Validators.required, Validators.min(0)]],
      freeShippingThreshold: [100, [Validators.required, Validators.min(0)]],
      metaTitle: ['Best Online Store - Shop Quality Products'],
      metaDescription: ['Shop the latest products with free shipping on orders over $100. Quality guaranteed!'],
      allowGuestCheckout: [true],
      enableReviews: [true],
      enableWishlist: [true],
      maintenanceMode: [false]
    });
  }

  loadSettings(): void {
    // TODO: Load from backend/localStorage
    const savedSettings = localStorage.getItem('storeSettings');
    if (savedSettings) {
      this.settingsForm.patchValue(JSON.parse(savedSettings));
    }
  }

  saveSettings(): void {
    if (this.settingsForm.invalid) {
      this.toastr.warning('Please fill all required fields');
      return;
    }

    this.isSaving = true;
    
    // Simulate API call
    setTimeout(() => {
      const settings = this.settingsForm.value;
      localStorage.setItem('storeSettings', JSON.stringify(settings));
      
      this.toastr.success('✅ Settings saved successfully!');
      this.isSaving = false;
    }, 1000);
  }

  resetForm(): void {
    if (confirm('Are you sure you want to reset all settings to default values?')) {
      this.initForm();
      this.toastr.info('Settings reset to default values');
    }
  }

  toggleSidebar(): void {
    this.isSidebarOpen = !this.isSidebarOpen;
  }
}
