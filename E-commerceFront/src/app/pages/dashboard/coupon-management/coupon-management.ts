// admin/coupons/coupon-management.component.ts - FIXED with UPDATE
import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { CouponService, CouponDto, CreateCouponDto, UpdateCouponDto, DiscountType, CouponStatus } from '../../../core/services/coupon-service';

@Component({
  selector: 'app-coupon-management',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './coupon-management.html',
  styleUrl: './coupon-management.scss'
})
export class CouponManagementComponent implements OnInit {
  private couponService = inject(CouponService);
  private toastr = inject(ToastrService);

  // Enums
  DiscountType = DiscountType;
  CouponStatus = CouponStatus;

  coupons: CouponDto[] = [];
  isLoading = false;
  showCreateModal = false;
  showUpdateModal = false; // ✅ Modal للـ Update
  isEditMode = false; // ✅ تتبع إذا كنا في وضع التعديل
  
  newCoupon: CreateCouponDto = this.getEmptyCouponDto();
  editingCoupon: UpdateCouponDto | null = null; // ✅ الكوبون اللي بنعدل فيه

  emailInput: string = '';
  emailList: string[] = [];

  ngOnInit(): void {
    this.loadCoupons();
  }

  loadCoupons(): void {
    this.isLoading = true;
    
    this.couponService.getAllCoupons().subscribe({
      next: (response) => {
        this.coupons = response.coupons || [];
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Error loading coupons:', error);
        this.toastr.error('Failed to load coupons');
        this.isLoading = false;
      }
    });
  }

  // ✅ فتح Modal الإنشاء
  openCreateModal(): void {
    this.isEditMode = false;
    this.showCreateModal = true;
    this.resetForm();
  }

  closeCreateModal(): void {
    this.showCreateModal = false;
    this.resetForm();
  }

  // ✅ فتح Modal التعديل
  openUpdateModal(coupon: CouponDto): void {
    this.isEditMode = true;
    this.showUpdateModal = true;
    
    this.editingCoupon = {
      id: coupon.id,
      code: coupon.code,
      description: coupon.description,
      discountType: coupon.discountType,
      discountValue: coupon.discountValue,
      minimumOrderAmount: coupon.minimumOrderAmount,
      maxDiscountAmount: coupon.maxDiscountAmount,
      usageLimit: coupon.usageLimit,
      startDate: new Date(coupon.startDate),
      endDate: coupon.endDate ? new Date(coupon.endDate) : undefined,
      status: coupon.status,
      productIds: coupon.productIds || [],
      categoryIds: coupon.categoryIds || []
    };
  }

  closeUpdateModal(): void {
    this.showUpdateModal = false;
    this.editingCoupon = null;
  }

  addEmail(): void {
    const email = this.emailInput.trim();
    if (!email) return;

    const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    if (!emailRegex.test(email)) {
      this.toastr.error('Invalid email format');
      return;
    }

    if (this.emailList.includes(email)) {
      this.toastr.warning('Email already added');
      return;
    }

    this.emailList.push(email);
    this.emailInput = '';
    this.toastr.success(`${email} added`);
  }

  removeEmail(email: string): void {
    this.emailList = this.emailList.filter(e => e !== email);
  }

  generateCouponCode(): void {
    const prefix = 'SAVE';
    const random = Math.random().toString(36).substring(2, 8).toUpperCase();
    
    if (this.isEditMode && this.editingCoupon) {
      this.editingCoupon.code = `${prefix}${random}`;
    } else {
      this.newCoupon.code = `${prefix}${random}`;
    }
  }

  // ✅ Create Coupon
  createCoupon(): void {
    console.log('🔄 Starting coupon creation...');
    
    if (!this.validateCoupon(this.newCoupon)) {
      console.log('❌ Validation failed');
      return;
    }

    const couponData: CreateCouponDto = {
      ...this.newCoupon,
      code: this.newCoupon.code.trim().toUpperCase(),
      startDate: new Date(this.newCoupon.startDate),
      endDate: this.newCoupon.endDate ? new Date(this.newCoupon.endDate) : undefined,
      sendToEmails: [...this.emailList],
      discountValue: Number(this.newCoupon.discountValue),
      minimumOrderAmount: this.newCoupon.minimumOrderAmount ? Number(this.newCoupon.minimumOrderAmount) : undefined,
      maxDiscountAmount: this.newCoupon.maxDiscountAmount ? Number(this.newCoupon.maxDiscountAmount) : undefined,
      usageLimit: this.newCoupon.usageLimit ? Number(this.newCoupon.usageLimit) : undefined
    };

    console.log('📤 Sending coupon data:', couponData);

    this.couponService.createCoupon(couponData).subscribe({
      next: (response) => {
        console.log('✅ Coupon created successfully:', response);
        this.toastr.success('Coupon created successfully! 🎉');
        this.loadCoupons();
        this.closeCreateModal();
      },
      error: (error) => {
        console.error('❌ Error creating coupon:', error);
        
        if (error.error?.errors) {
          const validationErrors = error.error.errors;
          Object.keys(validationErrors).forEach(key => {
            validationErrors[key].forEach((msg: string) => {
              this.toastr.error(`${key}: ${msg}`);
            });
          });
        } else {
          this.toastr.error(error.error?.message || 'Failed to create coupon');
        }
      }
    });
  }

  // ✅ Update Coupon
  updateCoupon(): void {
    if (!this.editingCoupon) return;

    console.log('🔄 Starting coupon update...');
    
    if (!this.validateCoupon(this.editingCoupon)) {
      console.log('❌ Validation failed');
      return;
    }

    const updateData: UpdateCouponDto = {
      ...this.editingCoupon,
      code: this.editingCoupon.code.trim().toUpperCase(),
      startDate: new Date(this.editingCoupon.startDate),
      endDate: this.editingCoupon.endDate ? new Date(this.editingCoupon.endDate) : undefined,
      discountValue: Number(this.editingCoupon.discountValue),
      minimumOrderAmount: this.editingCoupon.minimumOrderAmount ? Number(this.editingCoupon.minimumOrderAmount) : undefined,
      maxDiscountAmount: this.editingCoupon.maxDiscountAmount ? Number(this.editingCoupon.maxDiscountAmount) : undefined,
      usageLimit: this.editingCoupon.usageLimit ? Number(this.editingCoupon.usageLimit) : undefined
    };

    console.log('📤 Sending update data:', updateData);

    this.couponService.updateCoupon(this.editingCoupon.id, updateData).subscribe({
      next: (response) => {
        console.log('✅ Coupon updated successfully:', response);
        this.toastr.success('Coupon updated successfully! 🎉');
        this.loadCoupons();
        this.closeUpdateModal();
      },
      error: (error) => {
        console.error('❌ Error updating coupon:', error);
        this.toastr.error(error.error?.message || 'Failed to update coupon');
      }
    });
  }

  validateCoupon(coupon: CreateCouponDto | UpdateCouponDto): boolean {
    if (!coupon.code || coupon.code.trim().length < 4) {
      this.toastr.error('Coupon code must be at least 4 characters');
      return false;
    }

    if (!coupon.description || coupon.description.trim().length === 0) {
      this.toastr.error('Description is required');
      return false;
    }

    if (coupon.discountType !== DiscountType.FreeShipping) {
      if (!coupon.discountValue || coupon.discountValue <= 0) {
        this.toastr.error('Discount value must be greater than 0');
        return false;
      }

      if (coupon.discountType === DiscountType.Percentage && coupon.discountValue > 100) {
        this.toastr.error('Percentage discount cannot exceed 100%');
        return false;
      }
    }

    if (!coupon.startDate) {
      this.toastr.error('Start date is required');
      return false;
    }

    return true;
  }

  deleteCoupon(id: number): void {
    if (!confirm('Are you sure you want to delete this coupon?')) return;

    this.couponService.deleteCoupon(id).subscribe({
      next: () => {
        this.toastr.success('Coupon deleted successfully');
        this.loadCoupons();
      },
      error: (error) => {
        console.error('Error deleting coupon:', error);
        this.toastr.error('Failed to delete coupon');
      }
    });
  }

  resetForm(): void {
    this.newCoupon = this.getEmptyCouponDto();
    this.emailList = [];
    this.emailInput = '';
  }

  getEmptyCouponDto(): CreateCouponDto {
    return {
      code: '',
      description: '',
      discountType: DiscountType.Percentage,
      discountValue: 0,
      minimumOrderAmount: undefined,
      maxDiscountAmount: undefined,
      usageLimit: undefined,
      startDate: new Date(),
      endDate: undefined,
      productIds: [],
      categoryIds: [],
      sendToEmails: []
    };
  }

  getDiscountTypeLabel(type: number): string {
    return this.couponService.getDiscountTypeLabel(type);
  }

  getStatusBadgeClass(status: number): string {
    switch(status) {
      case CouponStatus.Active: return 'badge-success';
      case CouponStatus.Expired: return 'badge-danger';
      case CouponStatus.Disabled: return 'badge-warning';
      default: return 'badge-secondary';
    }
  }

  getStatusLabel(status: number): string {
    return this.couponService.getStatusLabel(status);
  }

  formatDate(date: Date): string {
    return new Date(date).toLocaleDateString('en-US', { 
      year: 'numeric', 
      month: 'short', 
      day: 'numeric' 
    });
  }
}