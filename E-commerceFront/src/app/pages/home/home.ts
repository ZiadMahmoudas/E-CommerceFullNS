// home.component.ts - WITH CART & WISHLIST
import { CommonModule, DecimalPipe } from '@angular/common';
import { Component, HostListener, OnInit, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CarouselModule, OwlOptions } from 'ngx-owl-carousel-o';
import { ToastrService } from 'ngx-toastr';
import { CategoryDto, ProductDto, ProductService } from '../../core/services/product-service';
import { CartService } from '../../core/services/cart-service';
import { WishlistService } from '../../core/services/wishlist-service';

@Component({
    selector: 'app-home',
    imports: [CarouselModule, DecimalPipe, RouterLink, CommonModule],
    templateUrl: './home.html',
    styleUrl: './home.scss'
})
export class Home implements OnInit {
    private productService = inject(ProductService);
    private cartService = inject(CartService);
    private wishlistService = inject(WishlistService);
    private toastr = inject(ToastrService);

    isSidebarOpen = false;
    isLoading = false;

    flashSales: ProductDto[] = [];
    bestSellingProducts: ProductDto[] = [];
    featuredProducts: ProductDto[] = [];
    newArrivals: ProductDto[] = [];
    categories: CategoryDto[] = [];

    // ✅ Track which products are in wishlist
    wishlistProductIds = new Set<number>();

    customOptions: OwlOptions = {
        loop: true,
        mouseDrag: true,
        touchDrag: true,
        pullDrag: false,
        dots: true,
        navSpeed: 700,
        navText: ['', ''],
        autoplay: true,
        autoplayTimeout: 3000,
        autoplayHoverPause: true,
        autoplaySpeed: 1000,
        nav: false,
        smartSpeed: 1000,
        responsive: {
            0: { items: 1 },
            600: { items: 1 },
            1000: { items: 1 }
        }
    };

    ngOnInit(): void {
        this.loadHomeData();
        this.loadWishlistState();
    }

    loadHomeData(): void {
        this.isLoading = true;

        this.productService.getAllCategories().subscribe({
            next: (response) => {
                this.categories = response.categories.filter(cat => cat.isActive);
                console.log('✅ Loaded categories:', this.categories);
            },
            error: (error) => {
                console.error('❌ Error loading categories:', error);
                this.toastr.error('Failed to load categories');
            }
        });

        this.productService.getFlashSales(4).subscribe({
            next: (response) => {
                this.flashSales = this.fixProductImages(response.products);
                console.log('✅ Flash sales with fixed images:', this.flashSales);
            },
            error: (error) => {
                console.error('❌ Error loading flash sales:', error);
            }
        });

        this.productService.getBestSellers(4).subscribe({
            next: (response) => {
                this.bestSellingProducts = this.fixProductImages(response.products);
                console.log('✅ Best sellers with fixed images:', this.bestSellingProducts);
            },
            error: (error) => {
                console.error('❌ Error loading best sellers:', error);
            }
        });

        this.productService.getFeaturedProducts(4).subscribe({
            next: (response) => {
                this.featuredProducts = this.fixProductImages(response.products);
                this.isLoading = false;
                console.log('✅ Featured products with fixed images:', this.featuredProducts);
            },
            error: (error) => {
                console.error('❌ Error loading featured products:', error);
                this.isLoading = false;
            }
        });

        this.productService.getNewArrivals(4).subscribe({
            next: (response) => {
                this.newArrivals = this.fixProductImages(response.products);
                console.log('✅ New arrivals with fixed images:', this.newArrivals);
            },
            error: (error) => {
                console.error('❌ Error loading new arrivals:', error);
            }
        });
    }

    // ✅ Load wishlist state to track which products are favorited
    loadWishlistState(): void {
        this.wishlistService.getWishlist().subscribe({
            next: (response) => {
                this.wishlistProductIds = new Set(
                    response.wishlist.items.map(item => item.productId)
                );
                console.log('✅ Loaded wishlist state:', this.wishlistProductIds);
            },
            error: (error) => {
                console.error('❌ Error loading wishlist state:', error);
            }
        });
    }

    // ✅ Check if product is in wishlist
    isInWishlist(productId: number): boolean {
        return this.wishlistProductIds.has(productId);
    }

    // ✅ Toggle wishlist (Add/Remove)
    toggleWishlist(event: Event, productId: number): void {
        event.stopPropagation(); // Prevent navigation
        event.preventDefault();

        const isCurrentlyInWishlist = this.isInWishlist(productId);

        if (isCurrentlyInWishlist) {
            // Remove from wishlist
            this.wishlistService.getWishlist().subscribe({
                next: (response) => {
                    const item = response.wishlist.items.find(i => i.productId === productId);
                    if (item) {
                        this.wishlistService.removeFromWishlist(item.id).subscribe({
                            next: () => {
                                this.wishlistProductIds.delete(productId);
                                this.toastr.success('Removed from wishlist', '💔');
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
            this.wishlistService.addToWishlist({ productId }).subscribe({
                next: () => {
                    this.wishlistProductIds.add(productId);
                    this.toastr.success('Added to wishlist', '❤️');
                },
                error: (error) => {
                    console.error('Error adding to wishlist:', error);
                    this.toastr.error('Failed to add to wishlist');
                }
            });
        }
    }

    // ✅ Add to Cart
    addToCart(event: Event, productId: number): void {
        event.stopPropagation(); // Prevent navigation
        event.preventDefault();

        this.cartService.addToCart({ productId, quantity: 1 }).subscribe({
            next: (response) => {
                this.toastr.success(response.message, '🛒 Added to Cart');
                console.log('✅ Product added to cart:', response.item);
            },
            error: (error) => {
                console.error('❌ Error adding to cart:', error);
                this.toastr.error(error.error?.message || 'Failed to add to cart');
            }
        });
    }

    fixProductImages(products: ProductDto[]): ProductDto[] {
        return products.map(product => ({
            ...product,
            imageUrl: product.imageUrl && product.imageUrl.trim() !== '' 
                ? product.imageUrl 
                : (product.images && product.images.length > 0 
                    ? product.images[0].imageUrl 
                    : '')
        }));
    }

    getProductImage(product: ProductDto): string {
        return product.imageUrl || '';
    }

    handleImageError(event: Event, product: ProductDto): void {
        const imgElement = event.target as HTMLImageElement;
        console.warn(`❌ Image failed to load for product: ${product.name}`, product.imageUrl);
        
        if (product.images && product.images.length > 0) {
            imgElement.src = product.images[0].imageUrl;
        } else {
            imgElement.src = '';
        }
        
        imgElement.onerror = null;
    }

    toggleSidebar(): void {
        this.isSidebarOpen = !this.isSidebarOpen;
    }

    @HostListener('document:keydown.escape', ['$event'])
    handleEscapeKey(event: Event): void {
        const keyboardEvent = event as KeyboardEvent;
        if (keyboardEvent.key === 'Escape' && this.isSidebarOpen) {
            this.isSidebarOpen = false;
        }
    }

    @HostListener('document:click', ['$event'])
    handleClickOutside(event: Event): void {
        const target = event.target as HTMLElement;
        const sidebar = document.querySelector('.categories-sidebar');
        const toggleBtn = document.querySelector('.mobile-sidebar-toggle');

        if (this.isSidebarOpen &&
            sidebar &&
            !sidebar.contains(target) &&
            toggleBtn &&
            !toggleBtn.contains(target)) {
            this.isSidebarOpen = false;
        }
    }

    getStars(rating: number): string[] {
        const fullStars = Math.floor(rating);
        const hasHalfStar = rating % 1 !== 0;
        const emptyStars = 5 - fullStars - (hasHalfStar ? 1 : 0);

        let stars: string[] = [];
        for (let i = 0; i < fullStars; i++) stars.push('★');
        if (hasHalfStar) stars.push('½');
        for (let i = 0; i < emptyStars; i++) stars.push('☆');

        return stars;
    }


    trackByProductId(index: number, product: ProductDto): number {
        return product?.id || index;
    }

    trackByCategoryId(index: number, category: CategoryDto): number {
        return category?.id || index;
    }
}