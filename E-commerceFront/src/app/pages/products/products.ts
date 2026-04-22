import { Component, inject, OnInit, ChangeDetectorRef } from '@angular/core';
import { CarouselModule, OwlOptions } from 'ngx-owl-carousel-o';
import { NgxSliderModule, Options } from '@angular-slider/ngx-slider';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { ProductDto, ProductFilterDto, ProductService } from '../../core/services/product-service';
import { ToastrService } from 'ngx-toastr';
import { Router } from '@angular/router';
import { WishlistService } from '../../core/services/wishlist-service';
import { CartService } from '../../core/services/cart-service';

@Component({
  selector: 'app-product-listing',
  standalone: true,
  templateUrl: './products.html',
  styleUrls: ['./products.scss'],
  imports: [CarouselModule, NgxSliderModule, FormsModule, CommonModule] 
})
export class Products implements OnInit {
  private productService = inject(ProductService);
  private wishlistService = inject(WishlistService);
  private cartService = inject(CartService);
  private toastr = inject(ToastrService);
  private cdr = inject(ChangeDetectorRef);
  private router = inject(Router);

  allProducts: ProductDto[] = [];
  filteredProducts: ProductDto[] = [];
  bestSellers: ProductDto[] = [];
  categories: { name: string; checked: boolean; id: number }[] = [];
  
  // ✅ Track wishlist items
  wishlistProductIds: Set<number> = new Set();

  isLoading = false;
  
  // Sort options
  sortBy: string = 'default';

  // Price Range Filter
  minPrice: number = 0;
  maxPrice: number = 5000;
  priceOptions: Options = {
    floor: 0,
    ceil: 5000,
    step: 50,
    translate: (value: number): string => {
      return '$' + value.toLocaleString();
    }
  };

  carouselOptions: OwlOptions = {
    loop: true,
    mouseDrag: true,
    touchDrag: true,
    pullDrag: false,
    dots: true,
    navSpeed: 700,
    nav: false,
    responsive: {
      0: { items: 1 }
    },
    autoplay: true,
    autoplayTimeout: 5000,
    autoplayHoverPause: true
  };

  ngOnInit(): void {
    this.loadData();
    this.loadWishlistData();
  }

  // ✅ Load wishlist to track which products are in it
  loadWishlistData(): void {
    this.wishlistService.getWishlist().subscribe({
      next: (response) => {
        this.wishlistProductIds = new Set(
          response.wishlist.items.map(item => item.productId)
        );
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Error loading wishlist:', error);
      }
    });
  }

  loadData(): void {
    this.isLoading = true;

    // Load Categories
    this.productService.getAllCategories().subscribe({
      next: (response) => {
        this.categories = response.categories
          .filter(cat => cat.isActive)
          .map(cat => ({
            name: cat.name,
            checked: false,
            id: cat.id
          }));
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('❌ Error loading categories:', error);
        this.toastr.error('Failed to load categories');
      }
    });

    // Load All Products
    this.productService.getAllProducts().subscribe({
      next: (response) => {
        this.allProducts = response.products.filter(p => p.isActive);
        this.filteredProducts = [...this.allProducts];
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('❌ Error loading products:', error);
        this.toastr.error('Failed to load products');
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });

    // Load Best Sellers
    this.productService.getBestSellers(6).subscribe({
      next: (response) => {
        this.bestSellers = response.products;
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('❌ Error loading best sellers:', error);
      }
    });
  }

  applyFilters(): void {
    const selectedCategories = this.categories
      .filter(c => c.checked)
      .map(c => c.id);

    const filter: ProductFilterDto = {
      categoryIds: selectedCategories.length > 0 ? selectedCategories : undefined,
      minPrice: this.minPrice,
      maxPrice: this.maxPrice,
      pageNumber: 1,
      pageSize: 100
    };

    this.isLoading = true;
    this.cdr.detectChanges();

    this.productService.getFilteredProducts(filter).subscribe({
      next: (response) => {
        this.filteredProducts = response.products;
        this.applySorting();
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('❌ Error filtering products:', error);
        this.toastr.error('Failed to filter products');
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  onCategoryChange(): void {
    this.applyFilters();
  }

  onPriceChange(): void {
    this.applyFilters();
  }

  onSortChange(): void {
    this.applySorting();
  }

  applySorting(): void {
    switch (this.sortBy) {
      case 'price-low':
        this.filteredProducts.sort((a, b) => a.price - b.price);
        break;
      case 'price-high':
        this.filteredProducts.sort((a, b) => b.price - a.price);
        break;
      case 'rating':
        this.filteredProducts.sort((a, b) => b.rating - a.rating);
        break;
      case 'newest':
        this.filteredProducts.sort((a, b) => b.id - a.id);
        break;
      default:
        break;
    }
    this.cdr.detectChanges();
  }

  clearFilters(): void {
    this.categories.forEach(cat => cat.checked = false);
    this.minPrice = 0;
    this.maxPrice = 5000;
    this.sortBy = 'default';
    this.filteredProducts = [...this.allProducts];
    this.applySorting();
    this.toastr.success('✅ Filters cleared');
    this.cdr.detectChanges();
  }

  getRatingStars(rating: number): string[] {
    const fullStars = Math.floor(rating);
    const halfStar = rating % 1 >= 0.5;
    const emptyStars = 5 - fullStars - (halfStar ? 1 : 0);

    let stars: string[] = [];
    for (let i = 0; i < fullStars; i++) { 
      stars.push('full'); 
    }
    if (halfStar) { 
      stars.push('half'); 
    }
    for (let i = 0; i < emptyStars; i++) { 
      stars.push('empty'); 
    }
    return stars;
  }

  getDiscountedPrice(product: ProductDto): number {
    if (product.discountPercentage > 0) {
      return product.price ;
    }
    return product.price;
  }

  hasDiscount(product: ProductDto): boolean {
    return product.discountPercentage > 0 && product.oldPrice !== undefined && product.oldPrice > product.price;
  }

  // ✅ Add to Cart
  addToCart(product: ProductDto): void {
    this.cartService.addToCart({ productId: product.id, quantity: 1 }).subscribe({
      next: (response) => {
        this.toastr.success(`✅ ${product.name} added to cart!`);
        this.cartService.loadCart(); // Refresh cart count
      },
      error: (error) => {
        console.error('Error adding to cart:', error);
        this.toastr.error('Failed to add to cart. Please try again.');
      }
    });
  }

  // ✅ Toggle Wishlist (Add or Remove)
  addToWishlist(product: ProductDto): void {
    const isInWishlist = this.wishlistProductIds.has(product.id);

    if (isInWishlist) {
      // Remove from wishlist
      this.wishlistService.getWishlist().subscribe({
        next: (response) => {
          const item = response.wishlist.items.find(i => i.productId === product.id);
          if (item) {
            this.wishlistService.removeFromWishlist(item.id).subscribe({
              next: () => {
                this.wishlistProductIds.delete(product.id);
                this.toastr.info(`💔 ${product.name} removed from wishlist`);
                this.cdr.detectChanges();
              },
              error: (error) => {
                console.error('Error removing from wishlist:', error);
                this.toastr.error('Failed to remove from wishlist');
              }
            });
          }
        }
      });
    } else {
      // Add to wishlist
      this.wishlistService.addToWishlist({ productId: product.id }).subscribe({
        next: () => {
          this.wishlistProductIds.add(product.id);
          this.toastr.success(`❤️ ${product.name} added to wishlist!`);
          this.cdr.detectChanges();
        },
        error: (error) => {
          console.error('Error adding to wishlist:', error);
          this.toastr.error('Failed to add to wishlist');
        }
      });
    }
  }

  // ✅ Check if product is in wishlist
  isInWishlist(productId: number): boolean {
    return this.wishlistProductIds.has(productId);
  }

  viewProduct(product: ProductDto): void {
    this.router.navigate(['/product-view', product.id]);
  }

  getProductImage(product: ProductDto): string {
    return product.imageUrl || 
           (product.images && product.images.length > 0 ? product.images[0].imageUrl : 'assets/images/placeholder-product.jpg');
  }

  handleImageError(event: Event): void {
    const imgElement = event.target as HTMLImageElement;
    imgElement.src = 'assets/images/placeholder-product.jpg';
    imgElement.onerror = null;
  }
}