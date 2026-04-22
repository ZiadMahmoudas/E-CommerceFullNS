// smartphones.component.ts - DYNAMIC VERSION
import { Component, OnInit, inject, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { Subscription, forkJoin } from 'rxjs';
import { ProductDto, ProductService, CategoryDto } from '../../../core/services/product-service';
import { DataSyncService } from '../../../core/services/data-sync-service';

@Component({
  selector: 'app-smartphones',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './smartphones.html',
  styleUrl: './smartphones.scss'
})
export class Smartphones implements OnInit, OnDestroy {
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private dataSyncService = inject(DataSyncService);
  private productService = inject(ProductService);
  private toastr = inject(ToastrService);
  
  private productsSubscription!: Subscription;
  private routeSubscription!: Subscription;

  // ✅ المتغيرات
  categoryName: string = '';
  categoryId: number = 0;
  categoryProducts: ProductDto[] = [];
  allCategories: CategoryDto[] = [];
  isLoading = true;
  error: string | null = null;

  ngOnInit(): void {
    console.log('🎯 Smartphones Component Initialized');
    
    // ✅ جلب الـ Categories أولاً
    this.loadCategoriesAndProducts();
  }

  private loadCategoriesAndProducts(): void {
    this.isLoading = true;

    // ✅ جلب الـ Categories من الـ API
    this.productService.getAllCategories().subscribe({
      next: (response) => {
        this.allCategories = response.categories || [];
        console.log('📊 Categories loaded:', this.allCategories);
        
        // ✅ بعد ما الـ Categories اتحملت، حدد الـ Category الحالي
        this.determineCurrentCategory();
      },
      error: (error) => {
        console.error('❌ Error loading categories:', error);
        this.isLoading = false;
        this.error = 'Failed to load categories';
      }
    });
  }

  private determineCurrentCategory(): void {
    this.routeSubscription = this.route.paramMap.subscribe(params => {
      const categorySlug = params.get('category')?.toLowerCase() || '';
      console.log('🔄 Route category slug:', categorySlug);
      
      if (categorySlug) {
        this.findCategoryBySlug(categorySlug);
      } else {
        this.findCategoryFromUrl();
      }
    });
  }

  private findCategoryBySlug(categorySlug: string): void {
    // ✅ البحث في الـ Categories عن الـ slug المناسب
    const foundCategory = this.allCategories.find(cat => 
      cat.name.toLowerCase().replace(/\s+/g, '') === categorySlug
    );

    if (foundCategory) {
      this.setCategory(foundCategory);
    } else {
      this.error = `Category "${categorySlug}" not found`;
      this.isLoading = false;
    }
  }

  private findCategoryFromUrl(): void {
    const currentUrl = this.router.url.toLowerCase();
    console.log('🔗 Current URL:', currentUrl);

    // ✅ البحث في الـ URL عن أي category موجود
    const foundCategory = this.allCategories.find(cat => 
      currentUrl.includes(cat.name.toLowerCase().replace(/\s+/g, ''))
    );

    if (foundCategory) {
      this.setCategory(foundCategory);
    } else {
      this.error = 'Category not found in URL';
      this.isLoading = false;
    }
  }

  private setCategory(category: CategoryDto): void {
    this.categoryId = category.id;
    this.categoryName = category.name;
    
    console.log('✅ Category set:', {
      id: this.categoryId,
      name: this.categoryName
    });

    // ✅ بعد ما حددنا الـ Category، نحمل المنتجات
    this.loadCategoryProducts();
  }

  loadCategoryProducts(): void {
    this.productsSubscription = this.dataSyncService.products$.subscribe({
      next: (allProducts) => {
        console.log('📦 Total products from service:', allProducts?.length || 0);
        
        if (allProducts && allProducts.length > 0) {
          // ✅ فلترة المنتجات حسب الـ categoryId
          this.categoryProducts = allProducts.filter(
            product => product.categoryId === this.categoryId
          );
          
          console.log('✅ Filtered products:', this.categoryProducts.length);
          
          this.isLoading = false;
          
          if (this.categoryProducts.length === 0) {
            this.error = `No ${this.categoryName} available at the moment`;
          }
        } else {
          console.log('❌ No products received from service');
          this.isLoading = false;
          this.error = `Failed to load ${this.categoryName}`;
        }
      },
      error: (error) => {
        console.error(`❌ Error loading products:`, error);
        this.isLoading = false;
        this.error = `Failed to load ${this.categoryName}`;
        this.toastr.error(`Failed to load ${this.categoryName}`);
      }
    });
  }

  // ✅ الدوال المساعدة - نفسها
  getProductImage(product: ProductDto): string {
    return product.imageUrl || 'assets/images/placeholder.jpg';
  }

  hasDiscount(product: ProductDto): boolean {
    return !!product.oldPrice && product.oldPrice > product.price;
  }

  getDiscountPercentage(product: ProductDto): number {
    if (!product.oldPrice || product.oldPrice <= product.price) return 0;
    return Math.round(((product.oldPrice - product.price) / product.oldPrice) * 100);
  }

  getStarRating(rating: number): string {
    const fullStars = Math.floor(rating);
    const halfStar = rating % 1 >= 0.5 ? 1 : 0;
    const emptyStars = 5 - fullStars - halfStar;
    return '★'.repeat(fullStars) + '½'.repeat(halfStar) + '☆'.repeat(emptyStars);
  }

  addToCart(product: ProductDto): void {
    if (product.stock === 0) {
      this.toastr.warning(`${product.name} is out of stock`);
      return;
    }
    this.toastr.success(`Added ${product.name} to cart`);
  }

  addToWishlist(product: ProductDto): void {
    this.toastr.info(`Added ${product.name} to wishlist`);
  }

  viewDetails(product: ProductDto): void {
    this.toastr.info(`Viewing details for ${product.name}`);
this.router.navigate(['/product-view', product.id]);    
  }

  refreshProducts(): void {
    this.isLoading = true;
    this.error = null;
    this.dataSyncService.refreshData();
    this.toastr.info(`Refreshing ${this.categoryName}...`);
  }

  trackByProductId(index: number, product: ProductDto): number {
    return product.id;
  }

  ngOnDestroy(): void {
    if (this.productsSubscription) {
      this.productsSubscription.unsubscribe();
    }
    if (this.routeSubscription) {
      this.routeSubscription.unsubscribe();
    }
  }
}