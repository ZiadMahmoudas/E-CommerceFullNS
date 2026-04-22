import { Component, inject } from '@angular/core';
import { CreateCategoryDto, ProductService, UpdateCategoryDto } from '../../../core/services/product-service';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { ActivatedRoute, Router } from '@angular/router';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-category-form',
  imports: [CommonModule,ReactiveFormsModule],
  templateUrl: './category-form.html',
  styleUrl: './category-form.scss'
})
export class CategoryForm {
 private fb = inject(FormBuilder);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private productService = inject(ProductService);
  private toastr = inject(ToastrService);

  categoryForm!: FormGroup;
  isEditMode = false;
  categoryId?: number;
  isSubmitting = false;

  ngOnInit(): void {
    this.initForm();
    this.checkEditMode();
  }

  initForm(): void {
    this.categoryForm = this.fb.group({
      name: ['', Validators.required],
      iconClass: ['', Validators.required],
      description: ['', Validators.required],
      isActive: [true]
    });
  }

  checkEditMode(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.isEditMode = true;
      this.categoryId = +id;
      this.loadCategory(this.categoryId);
    }
  }

  loadCategory(id: number): void {
    this.productService.getCategoryById(id).subscribe({
      next: (response) => {
        const category = response.category;
        this.categoryForm.patchValue({
          name: category.name,
          iconClass: category.iconClass,
          description: category.description,
          isActive: category.isActive
        });
      },
      error: (error) => {
        console.error('Error loading category:', error);
        this.toastr.error('Failed to load category');
        this.router.navigate(['/admin/categories']);
      }
    });
  }

  onSubmit(): void {
    if (this.categoryForm.invalid) {
      this.categoryForm.markAllAsTouched();
      this.toastr.warning('Please fill all required fields');
      return;
    }

    this.isSubmitting = true;
    const formValue = this.categoryForm.value;

    if (this.isEditMode && this.categoryId) {
      const updateDto: UpdateCategoryDto = {
        id: this.categoryId,
        ...formValue
      };

      this.productService.updateCategory(this.categoryId, updateDto).subscribe({
        next: () => {
          this.toastr.success('Category updated successfully');
          this.router.navigate(['/admin/categories']);
        },
        error: (error) => {
          console.error('Error updating category:', error);
          this.toastr.error('Failed to update category');
          this.isSubmitting = false;
        }
      });
    } else {
      const createDto: CreateCategoryDto = formValue;

      this.productService.createCategory(createDto).subscribe({
        next: () => {
          this.toastr.success('Category created successfully');
          this.router.navigate(['/admin/categories']);
        },
        error: (error) => {
          console.error('Error creating category:', error);
          this.toastr.error('Failed to create category');
          this.isSubmitting = false;
        }
      });
    }
  }

  goBack(): void {
    this.router.navigate(['/admin/categories']);
  }
}
