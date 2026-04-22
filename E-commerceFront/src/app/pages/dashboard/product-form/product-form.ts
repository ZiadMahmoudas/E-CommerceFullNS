// product-form.component.ts - ULTRA FAST VERSION
import { Component, inject, OnInit, OnDestroy, ChangeDetectorRef } from '@angular/core';
import { CategoryDto, CreateProductDto, ProductService, UpdateProductDto, ProductImageDto, ProductDto } from '../../../core/services/product-service';
import { FormArray, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { ActivatedRoute, Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormsModule } from '@angular/forms';
import { DataSyncService } from '../../../core/services/data-sync-service';
import { DomSanitizer, SafeUrl } from '@angular/platform-browser';

interface FilePreview {
  file: File;
  url: SafeUrl;
}

@Component({
  selector: 'app-product-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, FormsModule],
  templateUrl: './product-form.html',
  styleUrl: './product-form.scss'
})
export class ProductForm implements OnInit, OnDestroy {
  private fb = inject(FormBuilder);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private productService = inject(ProductService);
  private toastr = inject(ToastrService);
  private dataSync = inject(DataSyncService);
  private sanitizer = inject(DomSanitizer);
  private cdr = inject(ChangeDetectorRef); // ✅ CDR للاستجابة الفورية

  productForm!: FormGroup;
  categories: CategoryDto[] = [];
  isEditMode = false;
  productId?: number;
  isSubmitting = false;

  filePreviews: FilePreview[] = [];
  uploadedImages: ProductImageDto[] = [];
  isUploadingImages = false;
  primaryImageIndex = 0;

  ngOnInit(): void {
    this.initForm();
    this.loadCategories();
    this.checkEditMode();
  }

  ngOnDestroy(): void {
    this.cleanupFilePreviews();
  }

  private cleanupFilePreviews(): void {
    this.filePreviews.forEach(preview => {
      if (typeof preview.url === 'string') {
        URL.revokeObjectURL(preview.url);
      }
    });
  }

  initForm(): void {
    this.productForm = this.fb.group({
      name: ['', [Validators.required, Validators.minLength(2)]],
      description: ['', [Validators.required, Validators.minLength(10)]],
      price: [0, [Validators.required, Validators.min(0)]],
      oldPrice: [null],
      discountPercentage: [0, [Validators.min(0), Validators.max(100)]],
      stock: [0, [Validators.required, Validators.min(0)]],
      categoryId: ['', Validators.required],
      isFeatured: [false],
      isBestSeller: [false],
      isFlashSale: [false],
      isNewArrival: [false],
      isActive: [true],
      features: this.fb.array([])
    });
  }

  get features(): FormArray {
    return this.productForm.get('features') as FormArray;
  }

  addFeature(featureName: string = '', featureValue: string = ''): void {
    const featureGroup = this.fb.group({
      featureName: [featureName, Validators.required],
      featureValue: [featureValue, Validators.required],
      displayOrder: [this.features.length]
    });
    this.features.push(featureGroup);
    this.cdr.detectChanges(); // ✅ تحديث فوري للـ features
  }

  removeFeature(index: number): void {
    this.features.removeAt(index);
    // Update display orders
    this.features.controls.forEach((control, i) => {
      control.patchValue({ displayOrder: i });
    });
    this.cdr.detectChanges(); // ✅ تحديث فوري للـ features
  }

  loadCategories(): void {
    this.productService.getAllCategories().subscribe({
      next: (response) => {
        this.categories = response.categories?.filter(c => c.isActive) || [];
        this.cdr.detectChanges(); // ✅ تحديث فوري للقوائم
      },
      error: (error) => {
        console.error('Error loading categories:', error);
        this.toastr.error('Failed to load categories');
      }
    });
  }

  checkEditMode(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.isEditMode = true;
      this.productId = +id;
      this.loadProduct(this.productId);
    }
  }

  loadProduct(id: number): void {
    this.productService.getProductById(id).subscribe({
      next: (response) => {
        const product = response.product;
        this.populateForm(product);
        this.uploadedImages = product.images || [];
        this.cdr.detectChanges(); // ✅ تحديث فوري بعد تحميل المنتج
      },
      error: (error) => {
        console.error('Error loading product:', error);
        this.toastr.error('Failed to load product');
        this.router.navigate(['/admin']);
      }
    });
  }

  private populateForm(product: ProductDto): void {
    this.productForm.patchValue({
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
      isActive: product.isActive
    });

    // Clear and load features
    this.features.clear();
    product.features?.forEach(feature => {
      this.addFeature(feature.featureName, feature.featureValue);
    });
  }

  // Image Management - ✅ استجابة فورية
  onFilesSelected(event: any): void {
    const files: FileList = event.target.files;
    if (files.length > 0) {
      for (let i = 0; i < files.length; i++) {
        const file = files[i];
        if (file.type.startsWith('image/')) {
          const blobUrl = URL.createObjectURL(file);
          const safeUrl = this.sanitizer.bypassSecurityTrustUrl(blobUrl);
          
          this.filePreviews.push({
            file: file,
            url: safeUrl
          });
        }
      }
      event.target.value = '';
      this.cdr.detectChanges(); // ✅ تحديث فوري للـ previews
      this.toastr.info(`${files.length} image(s) selected`);
    }
  }

  removeSelectedFile(index: number): void {
    const preview = this.filePreviews[index];
    if (typeof preview.url === 'string') {
      URL.revokeObjectURL(preview.url);
    }
    this.filePreviews.splice(index, 1);
    
    if (this.primaryImageIndex >= this.filePreviews.length) {
      this.primaryImageIndex = Math.max(0, this.filePreviews.length - 1);
    }
    this.cdr.detectChanges(); // ✅ تحديث فوري
  }

  setPrimaryImageIndex(index: number): void {
    this.primaryImageIndex = index;
    this.cdr.detectChanges(); // ✅ تحديث فوري
  }

  getFilePreview(preview: FilePreview): SafeUrl {
    return preview.url;
  }

  // ✅ رفع الصور في الكريت والابديت
  uploadAllImages(): void {
    if (this.filePreviews.length === 0 || !this.productId) {
      this.toastr.warning('No images selected or product not saved');
      return;
    }

    this.isUploadingImages = true;
    this.cdr.detectChanges(); // ✅ تحديث فوري لحالة الرفع

    const files = this.filePreviews.map(p => p.file);

    this.productService.uploadMultipleProductImages(
      this.productId,
      files,
      this.primaryImageIndex
    ).subscribe({
      next: (response) => {
        this.isUploadingImages = false;
        this.toastr.success(`${files.length} image(s) uploaded successfully`);
        
        // نظف الملفات المؤقتة
        this.cleanupFilePreviews();
        this.filePreviews = [];
        this.primaryImageIndex = 0;
        
        // ✅ حدث الـ DataSync فوري
        if (response.images) {
          this.dataSync.updateProductImages(this.productId!, response.images);
          this.uploadedImages = response.images;
        }
        
        this.cdr.detectChanges(); // ✅ تحديث فوري بعد الرفع
      },
      error: (error) => {
        console.error('Error uploading images:', error);
        this.isUploadingImages = false;
        this.cdr.detectChanges(); // ✅ تحديث فوري في حالة الخطأ
        this.toastr.error('Failed to upload images');
      }
    });
  }

  setExistingImageAsPrimary(image: ProductImageDto): void {
    if (image.isPrimary) return;

    this.productService.setImageAsPrimary(image.id).subscribe({
      next: () => {
        this.toastr.success('Primary image updated');
        this.uploadedImages.forEach(img => {
          img.isPrimary = img.id === image.id;
        });
        this.dataSync.updateProductImages(this.productId!, this.uploadedImages);
        this.cdr.detectChanges(); // ✅ تحديث فوري
      },
      error: (error) => {
        console.error('Error setting primary image:', error);
        this.toastr.error('Failed to set primary image');
      }
    });
  }

  deleteExistingImage(image: ProductImageDto): void {
    if (!confirm(`Delete this image${image.isPrimary ? ' (Primary)' : ''}?`)) return;

    this.productService.deleteProductImage(image.id).subscribe({
      next: () => {
        this.toastr.success('Image deleted successfully');
        this.uploadedImages = this.uploadedImages.filter(img => img.id !== image.id);
        this.dataSync.updateProductImages(this.productId!, this.uploadedImages);
        this.cdr.detectChanges(); // ✅ تحديث فوري
      },
      error: (error) => {
        console.error('Error deleting image:', error);
        this.toastr.error('Failed to delete image');
      }
    });
  }

  // Form Submission - ✅ استجابة فورية
  onSubmit(): void {
    if (this.productForm.invalid) {
      this.markFormGroupTouched(this.productForm);
      this.toastr.warning('Please fill all required fields correctly');
      return;
    }

    this.isSubmitting = true;
    this.cdr.detectChanges(); // ✅ تحديث فوري لحالة التقديم

    const formValue = this.productForm.value;

    if (this.isEditMode && this.productId) {
      this.updateProduct(formValue);
    } else {
      this.createProduct(formValue);
    }
  }

  private updateProduct(formValue: any): void {
    const updateDto: UpdateProductDto = {
      id: this.productId!,
      ...formValue
    };

    this.productService.updateProduct(this.productId!, updateDto).subscribe({
      next: () => {
        this.toastr.success('Product updated successfully');
        this.isSubmitting = false;
        this.cdr.detectChanges(); // ✅ تحديث فوري
        
        // ✅ حدث الـ DataSync
        this.refreshProductInDataSync();
        
        // ✅ رفع الصور إذا كانت موجودة
        if (this.filePreviews.length > 0) {
          this.uploadAllImages();
        } else {
          this.router.navigate(['/admin']);
        }
      },
      error: (error) => {
        console.error('Error updating product:', error);
        this.toastr.error('Failed to update product');
        this.isSubmitting = false;
        this.cdr.detectChanges(); // ✅ تحديث فوري في حالة الخطأ
      }
    });
  }

  private createProduct(formValue: any): void {
    const createDto: CreateProductDto = {
      ...formValue,
      features: formValue.features || []
    };

    this.productService.createProduct(createDto).subscribe({
      next: (response) => {
        const newProduct = response.product;
        this.toastr.success('Product created successfully');
        this.productId = newProduct.id;
        this.isEditMode = true;
        this.isSubmitting = false;
        
        // ✅ أضف للـ DataSync فوري
        this.dataSync.addProduct(newProduct);
        this.cdr.detectChanges(); // ✅ تحديث فوري

        // ✅ رفع الصور إذا كانت موجودة - في الكريت برضوا!
        if (this.filePreviews.length > 0) {
          this.uploadAllImages();
        } else {
          this.router.navigate(['/admin']);
        }
      },
      error: (error) => {
        console.error('Error creating product:', error);
        this.toastr.error('Failed to create product');
        this.isSubmitting = false;
        this.cdr.detectChanges(); // ✅ تحديث فوري في حالة الخطأ
      }
    });
  }

  private refreshProductInDataSync(): void {
    if (this.productId) {
      this.productService.getProductById(this.productId).subscribe({
        next: (response) => {
          this.dataSync.updateProduct(response.product);
        },
        error: (error) => {
          console.error('Error refreshing product in DataSync:', error);
        }
      });
    }
  }

  private markFormGroupTouched(formGroup: FormGroup): void {
    Object.keys(formGroup.controls).forEach(key => {
      const control = formGroup.get(key);
      if (control instanceof FormGroup) {
        this.markFormGroupTouched(control);
      } else {
        control?.markAsTouched();
      }
    });
  }

  goBack(): void {
    this.router.navigate(['/admin']);
  }

  // ✅ التحقق من إمكانية رفع الصور
  canUploadImages(): boolean {
    return !!this.productId; // ✅ في الكريت والابديت
  }
}