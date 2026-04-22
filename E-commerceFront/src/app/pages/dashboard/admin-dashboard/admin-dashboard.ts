// admin-dashboard.component.ts - ULTRA FAST VERSION
import { Component, OnInit, inject, OnDestroy, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { ProductService, ProductDto } from '../../../core/services/product-service';
import { ToastrService } from 'ngx-toastr';
import { FormsModule } from '@angular/forms';
import { Subscription } from 'rxjs';
import { DataSyncService } from '../../../core/services/data-sync-service';

interface User {
  userName: string;
  role: string;
}

@Component({
  selector: 'app-admin-dashboard',
  standalone: true,
  imports: [CommonModule, RouterOutlet, RouterLinkActive, RouterLink, FormsModule],
  templateUrl: './admin-dashboard.html',
  styleUrls: ['./admin-dashboard.scss']
})
export class AdminDashboard implements OnInit, OnDestroy {
  private productService = inject(ProductService);
  private toastr = inject(ToastrService);
  private router = inject(Router);
  private dataSync = inject(DataSyncService);
  private cdr = inject(ChangeDetectorRef); // ✅ CDR للاستجابة الفورية

  private dataSubscription!: Subscription;

  isSidebarOpen = true;
  isLoading = false; // ✅ ابدأ بـ false علشان مفيش لاج
  
  currentUser: User = {
    userName: 'Admin User',
    role: 'Administrator'
  };

  // Statistics
  totalProducts = 0;
  totalCategories = 0;
  activeProducts = 0;
  totalStock = 0;

  // Products List with Pagination
  allProducts: ProductDto[] = [];
  filteredProducts: ProductDto[] = [];
  currentPage = 1;
  pageSize = 10;
  totalPages = 0;
  searchTerm = '';
  selectedCategory = 'all';
  categories: string[] = [];

  ngOnInit(): void {
    this.loadDashboardData();
    
    // ✅ الاستماع الفوري مع CDR
    this.dataSubscription = this.dataSync.products$.subscribe(products => {
      this.allProducts = products;
      this.applyFilters();
      this.updateStatistics();
      this.updateCategoriesList();
      this.cdr.detectChanges(); // ✅ تحديث فوري للـ UI
    });
  }

  ngOnDestroy(): void {
    if (this.dataSubscription) {
      this.dataSubscription.unsubscribe();
    }
  }

  loadDashboardData(): void {
    // ✅ لا حاجة لـ loading - البيانات بتكون جاهزة من الـ DataSync
    this.productService.getAllCategories().subscribe({
      next: (response) => {
        this.totalCategories = response.categories?.length || 0;
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Error loading categories:', error);
        this.totalCategories = 0;
      }
    });
  }

  private updateStatistics(): void {
    this.totalProducts = this.allProducts.length;
    this.activeProducts = this.allProducts.filter(p => p.isActive).length;
    this.totalStock = this.allProducts.reduce((sum, p) => sum + (p.stock || 0), 0);
  }

  private updateCategoriesList(): void {
    const uniqueCategories = [...new Set(this.allProducts.map(p => p.categoryName).filter(Boolean))];
    this.categories = uniqueCategories.sort();
  }

  // Search and Filter - ✅ استجابة فورية
  applyFilters(): void {
    let filtered = [...this.allProducts];

    if (this.searchTerm) {
      const searchLower = this.searchTerm.toLowerCase();
      filtered = filtered.filter(product => 
        product.name?.toLowerCase().includes(searchLower) ||
        product.description?.toLowerCase().includes(searchLower)
      );
    }

    if (this.selectedCategory !== 'all') {
      filtered = filtered.filter(product => 
        product.categoryName === this.selectedCategory
      );
    }

    this.filteredProducts = filtered;
    this.totalPages = Math.ceil(this.filteredProducts.length / this.pageSize) || 1;
    
    if (this.currentPage > this.totalPages) {
      this.currentPage = Math.max(1, this.totalPages);
    }
    
    this.cdr.detectChanges(); // ✅ تحديث فوري للباجينيشن
  }

  // Pagination methods
  get paginatedProducts(): ProductDto[] {
    const startIndex = (this.currentPage - 1) * this.pageSize;
    const endIndex = startIndex + this.pageSize;
    return this.filteredProducts.slice(startIndex, endIndex);
  }

  goToPage(page: number): void {
    if (page >= 1 && page <= this.totalPages) {
      this.currentPage = page;
      this.cdr.detectChanges(); // ✅ تحديث فوري
    }
  }

  nextPage(): void {
    if (this.currentPage < this.totalPages) {
      this.currentPage++;
      this.cdr.detectChanges(); // ✅ تحديث فوري
    }
  }

  previousPage(): void {
    if (this.currentPage > 1) {
      this.currentPage--;
      this.cdr.detectChanges(); // ✅ تحديث فوري
    }
  }

  getPageNumbers(): number[] {
    const pages: number[] = [];
    const maxVisiblePages = 5;
    
    let startPage = Math.max(1, this.currentPage - Math.floor(maxVisiblePages / 2));
    let endPage = Math.min(this.totalPages, startPage + maxVisiblePages - 1);
    
    if (endPage - startPage + 1 < maxVisiblePages) {
      startPage = Math.max(1, endPage - maxVisiblePages + 1);
    }
    
    for (let i = startPage; i <= endPage; i++) {
      pages.push(i);
    }
    
    return pages;
  }

  // Product actions - ✅ استجابة فورية
  editProduct(productId: number): void {
    this.router.navigate(['/admin/products/edit', productId]);
  }

  deleteProduct(product: ProductDto): void {
    if (confirm(`Are you sure you want to delete "${product.name}"?`)) {
      // ✅ حذف فوري من الـ UI أولاً
      this.dataSync.deleteProduct(product.id);
      this.cdr.detectChanges(); // ✅ تحديث فوري
      
      this.productService.deleteProduct(product.id).subscribe({
        next: () => {
          this.toastr.success('Product deleted successfully');
        },
        error: (error) => {
          console.error('Error deleting product:', error);
          this.toastr.error('Failed to delete product');
          // ✅ إعادة المنتج في حالة الخطأ
          this.dataSync.refreshData();
        }
      });
    }
  }

  toggleProductStatus(product: ProductDto): void {
    const updateDto = {
      id: product.id,
      name: product.name,
      description: product.description,
      price: product.price,
      oldPrice: product.oldPrice,
      discountPercentage: product.discountPercentage,
      stock: product.stock,
      categoryId: product.categoryId,
      isFeatured: product.isFeatured,
      isBestSeller: product.isBestSeller,
      isFlashSale: product.isFlashSale,
      isNewArrival: product.isNewArrival,
      isActive: !product.isActive,
      features: product.features?.map(f => ({
        featureName: f.featureName,
        featureValue: f.featureValue,
        displayOrder: f.displayOrder
      })) || []
    };

    // ✅ تحديث فوري أولاً
    const updatedProduct = { ...product, isActive: !product.isActive };
    this.dataSync.updateProduct(updatedProduct);
    this.cdr.detectChanges(); // ✅ تحديث فوري

    this.productService.updateProduct(product.id, updateDto).subscribe({
      next: () => {
        this.toastr.success(`Product ${!product.isActive ? 'activated' : 'deactivated'} successfully`);
      },
      error: (error) => {
        console.error('Error updating product status:', error);
        this.toastr.error('Failed to update product status');
        // ✅ إعادة الحالة الأصلية في حالة الخطأ
        this.dataSync.updateProduct(product);
      }
    });
  }

  // Get product image with fallback
  getProductImage(product: ProductDto): string {
    if (product.imageUrl) return product.imageUrl;
    if (product.images && product.images.length > 0) {
      return product.images[0].imageUrl;
    }
    return 'assets/images/placeholder.jpg';
  }

  // Handle image errors
  handleImageError(event: Event): void {
    const imgElement = event.target as HTMLImageElement;
    imgElement.src = 'assets/images/placeholder.jpg';
  }

  toggleSidebar(): void {
    this.isSidebarOpen = !this.isSidebarOpen;
    this.cdr.detectChanges(); // ✅ تحديث فوري للـ sidebar
  }

  logout(): void {
    this.toastr.success('Logged out successfully');
    this.router.navigate(['/login']);
  }

  // ✅ تحديث يدوي سريع
  refreshData(): void {
    this.dataSync.refreshData();
  }
}