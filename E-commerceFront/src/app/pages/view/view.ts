// product-view.component.ts
import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { ProductDto, ProductImageDto, ProductService } from '../../core/services/product-service';
import { WishlistService } from '../../core/services/wishlist-service';
import { CartService } from '../../core/services/cart-service';

interface Review {
  id?: number;
  rating: number;
  title: string;
  content: string;
  reviewerName: string;
  date?: Date;
}

@Component({
  selector: 'app-product-view',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule],
  templateUrl: './view.html',
  styleUrls: ['./view.scss']
})
export class View implements OnInit {
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private productService = inject(ProductService);
  private toastr = inject(ToastrService);
  private wishlistService = inject(WishlistService);
  private cartService = inject(CartService)
  product: ProductDto | null = null;
  isLoading = true;
  error: string | null = null;
  
  // Image Gallery
  selectedImageIndex = 0;
  quantity = 1;
  
  // Tabs
  activeTab: 'description' | 'specifications' | 'reviews' = 'description';
  
  // Reviews
  showReviewModal = false;
  newReview: Review = {
    rating: 0,
    title: '',
    content: '',
    reviewerName: ''
  };

  loadProduct(): void {
    const productId = this.route.snapshot.paramMap.get('id');
    
    if (!productId) {
      this.error = 'Product not found';
      this.isLoading = false;
      return;
    }

    this.productService.getProductById(+productId).subscribe({
      next: (response) => {
        this.product = response.product;
        this.isLoading = false;
        
        // Set primary image as selected
        if (this.product.images && this.product.images.length > 0) {
          const primaryIndex = this.product.images.findIndex(img => img.isPrimary);
          this.selectedImageIndex = primaryIndex >= 0 ? primaryIndex : 0;
        }
      },
      error: (error) => {
        console.error('Error loading product:', error);
        this.error = 'Failed to load product';
        this.isLoading = false;
        this.toastr.error('Failed to load product');
      }
    });
  }

  // Tab Methods
  setActiveTab(tab: 'description' | 'specifications' | 'reviews'): void {
    this.activeTab = tab;
  }

  // Image Gallery Methods
  selectImage(index: number): void {
    this.selectedImageIndex = index;
  }

  nextImage(): void {
    if (this.product && this.product.images.length > 0) {
      this.selectedImageIndex = (this.selectedImageIndex + 1) % this.product.images.length;
    }
  }

  previousImage(): void {
    if (this.product && this.product.images.length > 0) {
      this.selectedImageIndex = (this.selectedImageIndex - 1 + this.product.images.length) % this.product.images.length;
    }
  }

  handleImageError(event: Event): void {
    const img = event.target as HTMLImageElement;
    img.src = 'assets/images/placeholder.jpg';
  }

  // Quantity Methods
  increaseQuantity(): void {
    if (this.product && this.quantity < this.product.stock) {
      this.quantity++;
    }
  }

  decreaseQuantity(): void {
    if (this.quantity > 1) {
      this.quantity--;
    }
  }

  validateQuantity(): void {
    if (this.product) {
      if (this.quantity < 1) this.quantity = 1;
      if (this.quantity > this.product.stock) this.quantity = this.product.stock;
    }
  }

  // Review Methods
  openReviewModal(): void {
    this.showReviewModal = true;
  }

  closeReviewModal(): void {
    this.showReviewModal = false;
    this.resetReviewForm();
  }

  setRating(rating: number): void {
    this.newReview.rating = rating;
  }

  submitReview(): void {
    if (!this.isReviewValid()) return;

    // Here you would typically send the review to your backend
    console.log('Submitting review:', this.newReview);
    
    // Simulate review submission
    this.toastr.success('Thank you for your review!');
    
    // In a real app, you would update the product's rating and reviews count
    if (this.product) {
      // This is just a simulation - in real app, update via API
      this.product.reviewsCount += 1;
      
      // Update rating (simple average calculation)
      const newRating = (this.product.rating * (this.product.reviewsCount - 1) + this.newReview.rating) / this.product.reviewsCount;
      this.product.rating = Math.round(newRating * 10) / 10;
    }
    
    this.closeReviewModal();
  }

  resetReviewForm(): void {
    this.newReview = {
      rating: 0,
      title: '',
      content: '',
      reviewerName: ''
    };
  }

  isReviewValid(): boolean {
    return this.newReview.rating > 0 && 
           this.newReview.title.trim().length > 0 && 
           this.newReview.content.trim().length > 0 && 
           this.newReview.reviewerName.trim().length > 0;
  }
wishlistProductIds = new Set<number>();
    // ✅ Check if product is in wishlist
    isInWishlist(productId: number): boolean {
        return this.wishlistProductIds.has(productId);
    }


// ✅ إصلاح الـ Add to Cart
addToCart(event: Event, productId: number): void {
  event.stopPropagation(); // بس stop propagation من غير prevent default
  
  console.log('🛒 Adding to cart:', {
    productId: productId,
    quantity: this.quantity,
    productName: this.product?.name
  });

  // تأكد من الـ productId
  if (!productId || productId <= 0) {
    console.error('❌ Invalid product ID:', productId);
    this.toastr.error('Invalid product');
    return;
  }

  // تأكد من الـ quantity
  if (this.quantity < 1 || (this.product && this.quantity > this.product.stock)) {
    this.toastr.warning('Invalid quantity');
    return;
  }

  this.cartService.addToCart({ productId, quantity: this.quantity }).subscribe({
    next: (response) => {
      console.log('✅ Cart response:', response);
      this.toastr.success('Added to cart! 🛒', 'Success');
      
      // Optional: Add animation effect
      this.animateCartButton();
    },
    error: (error) => {
      console.error('❌ Cart error:', error);
      
      let errorMessage = 'Failed to add to cart';
      if (error.error?.message) {
        errorMessage = error.error.message;
      } else if (error.status === 401) {
        errorMessage = 'Please login to add to cart';
      }
      
      this.toastr.error(errorMessage);
    }
  });
}

ngOnInit(): void {
  this.loadProduct();
  this.loadWishlist(); // ✅ تحميل الـ wishlist
}

// ✅ تحميل الـ wishlist من الـ API
private loadWishlist(): void {
  this.wishlistService.getWishlist().subscribe({
    next: (response) => {
      // مسح الـ Set الأول
      this.wishlistProductIds.clear();
      
      // إضافة كل الـ product IDs من الـ wishlist
      response.wishlist.items.forEach(item => {
        this.wishlistProductIds.add(item.productId);
      });
      
      console.log('❤️ Loaded wishlist:', Array.from(this.wishlistProductIds));
    },
    error: (error) => {
      console.error('Error loading wishlist:', error);
    }
  });
}



// ✅ Toggle wishlist (مبسّط)
toggleWishlist(event: Event, productId: number): void {
  event.stopPropagation();
  
  console.log('❤️ Toggling wishlist for product:', productId);

  const isCurrentlyInWishlist = this.isInWishlist(productId);

  if (isCurrentlyInWishlist) {
    // Remove from wishlist
    this.removeFromWishlist(productId);
  } else {
    // Add to wishlist
    this.addToWishlist(productId);
  }
}

// ✅ Add to wishlist (مبسّط)
private addToWishlist(productId: number): void {
  this.wishlistService.addToWishlist({ productId }).subscribe({
    next: (response) => {
      this.wishlistProductIds.add(productId);
      this.toastr.success('Added to wishlist! ❤️', 'Success');
      this.animateWishlistButton();
    },
    error: (error) => {
      console.error('Error adding to wishlist:', error);
      this.toastr.error('Failed to add to wishlist');
    }
  });
}

// ✅ Remove from wishlist (مبسّط)
private removeFromWishlist(productId: number): void {
  // أولاً نجيب الـ wishlist item ID
  this.wishlistService.getWishlist().subscribe({
    next: (response) => {
      const item = response.wishlist.items.find(i => i.productId === productId);
      if (item) {
        this.wishlistService.removeFromWishlist(item.id).subscribe({
          next: () => {
            this.wishlistProductIds.delete(productId);
            this.toastr.success('Removed from wishlist 💔', 'Success');
            this.animateWishlistButton();
          },
          error: (error) => {
            console.error('Error removing from wishlist:', error);
            this.toastr.error('Failed to remove from wishlist');
          }
        });
      }
    },
    error: (error) => {
      console.error('Error getting wishlist:', error);
    }
  });
}

// ✅ Animation للـ wishlist button
private animateWishlistButton(): void {
  const wishlistBtn = document.querySelector('.btn-wishlist') as HTMLElement;
  if (wishlistBtn) {
    wishlistBtn.style.transform = 'scale(1.2)';
    setTimeout(() => {
      wishlistBtn.style.transform = 'scale(1)';
    }, 300);
  }
}
// ✅ Animation للـ cart button
private animateCartButton(): void {
  const cartBtn = document.querySelector('.add-to-cart-btn') as HTMLElement;
  if (cartBtn) {
    cartBtn.style.transform = 'scale(0.95)';
    setTimeout(() => {
      cartBtn.style.transform = 'scale(1)';
    }, 150);
  }
}

  buyNow(): void {
    if (!this.product) return;
    
    this.toastr.info(`Proceeding to checkout with ${this.product.name}`);
    // Navigate to checkout or handle buy now logic
  }

  // Helper Methods
  get selectedImage(): ProductImageDto | null {
    if (!this.product || !this.product.images.length) return null;
    return this.product.images[this.selectedImageIndex];
  }

  get hasDiscount(): boolean {
    return !!this.product?.oldPrice && this.product.oldPrice > this.product.price;
  }

  get discountPercentage(): number {
    if (!this.product?.oldPrice || this.product.oldPrice <= this.product.price) return 0;
    return Math.round(((this.product.oldPrice - this.product.price) / this.product.oldPrice) * 100);
  }

  get starRating(): string {
    if (!this.product?.rating) return '☆☆☆☆☆';
    
    const fullStars = Math.floor(this.product.rating);
    const halfStar = this.product.rating % 1 >= 0.5 ? 1 : 0;
    const emptyStars = 5 - fullStars - halfStar;
    
    return '★'.repeat(fullStars) + '½'.repeat(halfStar) + '☆'.repeat(emptyStars);
  }

  // Navigation
  goBack(): void {
    this.router.navigate(['/Products']);
  }

  navigateToCategory(): void {
    if (this.product?.categoryName) {
      const categorySlug = this.product.categoryName.toLowerCase().replace(/\s+/g, '');
      this.router.navigate(['/' + categorySlug]);
    }
  }
}