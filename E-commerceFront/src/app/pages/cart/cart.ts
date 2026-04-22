// cart/cart.ts - ADD COUPON FUNCTIONALITY
import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { CouponService, CouponValidationResultDto } from '../../core/services/coupon-service';
import { CartService, CartSummaryDto } from '../../core/services/cart-service';

@Component({
  selector: 'app-cart',
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './cart.html',
  styleUrl: './cart.scss',
})
export class Cart implements OnInit {
  private cartService = inject(CartService);
  private couponService = inject(CouponService);
  private router = inject(Router);
  private toastr = inject(ToastrService);

  cartData: CartSummaryDto | null = null;
  couponCode: string = '';
  isLoading = false;
  isApplyingCoupon = false;
  
  // ✅ Coupon state
  appliedCoupon: CouponValidationResultDto | null = null;
  couponDiscount: number = 0;
  isFreeShipping: boolean = false;

  ngOnInit(): void {
    this.loadCart();
  }

  loadCart(): void {
    this.isLoading = true;
    this.cartService.getCart().subscribe({
      next: (response) => {
        this.cartData = response.cart;
        this.isLoading = false;
        this.recalculateTotal();
      },error: (error) => {
        console.error('Error loading cart:', error);
        this.isLoading = false;
      }
    });
  }

  updateQuantity(itemId: number, quantity: number): void {
    if (quantity < 1) {
      quantity = 1;
    }

    this.cartService.updateCartItem(itemId, { quantity }).subscribe({
      next: () => {
        this.loadCart();
        // إعادة حساب الخصم إذا كان في كوبون مطبق
        if (this.appliedCoupon) {
          this.applyCoupon();
        }
      },
      error: (error) => console.error('Error updating quantity:', error)
    });
  }

  removeItem(itemId: number): void {
    if (confirm('Are you sure you want to remove this item?')) {
      this.cartService.removeFromCart(itemId).subscribe({
        next: () => {
          this.loadCart();
          // إعادة حساب الخصم
          if (this.appliedCoupon) {
            this.applyCoupon();
          }
        },
        error: (error) => console.error('Error removing item:', error)
      });
    }
  }

  clearCart(): void {
    if (confirm('Are you sure you want to clear your cart?')) {
      this.cartService.clearCart().subscribe({
        next: () => {
          this.loadCart();
          this.clearCoupon();
        },
        error: (error) => console.error('Error clearing cart:', error)
      });
    }
  }

  // ✅ Apply Coupon
  applyCoupon(): void {
    if (!this.couponCode || !this.cartData) {
      this.toastr.warning('Please enter a coupon code');
      return;
    }

    if (this.cartData.items.length === 0) {
      this.toastr.warning('Your cart is empty');
      return;
    }

    this.isApplyingCoupon = true;

    const productIds = this.cartData.items.map(item => item.productId);

    this.couponService.validateCoupon({
      code: this.couponCode,
      orderAmount: this.cartData.subtotal,
      productIds: productIds
    }).subscribe({
      next: (response) => {
        this.appliedCoupon = response.result;
        this.couponDiscount = response.result.discountAmount;
        this.isFreeShipping = response.result.isFreeShipping;
        this.recalculateTotal();
        this.toastr.success(response.message, '🎉 Coupon Applied!');
        this.isApplyingCoupon = false;
      },
      error: (error) => {
        console.error('Error applying coupon:', error);
        this.toastr.error(error.error?.message || 'Invalid coupon code');
        this.clearCoupon();
        this.isApplyingCoupon = false;
      }
    });
  }

  // ✅ Remove Coupon
  clearCoupon(): void {
    this.appliedCoupon = null;
    this.couponDiscount = 0;
    this.isFreeShipping = false;
    this.couponCode = '';
    this.recalculateTotal();
  }

  // ✅ Recalculate Total with Coupon
  recalculateTotal(): void {
    if (!this.cartData) return;

    const shipping = this.isFreeShipping ? 0 : this.cartData.shippingCost;
    this.cartData.total = this.cartData.subtotal - this.couponDiscount + shipping;
  }

  // ✅ Get Final Total
  getFinalTotal(): number {
    if (!this.cartData) return 0;
    return this.cartData.subtotal - this.couponDiscount + (this.isFreeShipping ? 0 : this.cartData.shippingCost);
  }

  processToCheckout(): void {
    this.router.navigateByUrl('/CheckOut');
  }
}