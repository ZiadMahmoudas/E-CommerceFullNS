import { Component, inject } from '@angular/core';
import { CategoryDto, ProductService } from '../../../core/services/product-service';
import { ToastrService } from 'ngx-toastr';
import { CommonModule } from '@angular/common';
import { RouterLink, RouterLinkActive } from '@angular/router';

@Component({
  selector: 'app-all-category',
  imports: [CommonModule,RouterLink,RouterLinkActive],
  templateUrl: './all-category.html',
  styleUrl: './all-category.scss'
})
export class AllCategory {
 private productService = inject(ProductService);
  private toastr = inject(ToastrService);

  isSidebarOpen = true;
  isLoading = false;
  categories: CategoryDto[] = [];

  ngOnInit(): void {
    this.loadCategories();
  }

  loadCategories(): void {
    this.isLoading = true;

    this.productService.getAllCategories().subscribe({
      next: (response) => {
        this.categories = response.categories;
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Error loading categories:', error);
        this.toastr.error('Failed to load categories');
        this.isLoading = false;
      }
    });
  }

  toggleSidebar(): void {
    this.isSidebarOpen = !this.isSidebarOpen;
  }

  deleteCategory(categoryId: number): void {
    if (confirm('Are you sure you want to delete this category? All products in this category will need to be reassigned.')) {
      this.productService.deleteCategory(categoryId).subscribe({
        next: () => {
          this.toastr.success('Category deleted successfully');
          this.loadCategories();
        },
        error: (error) => {
          console.error('Error deleting category:', error);
          this.toastr.error('Failed to delete category. It may have products assigned to it.');
        }
      });
    }
  }
}
