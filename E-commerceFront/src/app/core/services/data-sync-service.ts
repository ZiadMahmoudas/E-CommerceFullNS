// data-sync.service.ts - ULTRA FAST VERSION
import { Injectable, inject } from '@angular/core';
import { BehaviorSubject, catchError, map, Observable, of, tap } from 'rxjs';
import { ProductDto, ProductService } from '../services/product-service';

@Injectable({
  providedIn: 'root'
})
export class DataSyncService {
  private productService = inject(ProductService);

  private productsSubject = new BehaviorSubject<ProductDto[]>([]);
  public products$ = this.productsSubject.asObservable();

  constructor() {
    this.loadInitialData();
        this.refreshData(); 
  }

  // ✅ تحميل سريع بدون تعقيد
  private loadInitialData(): void {
    this.productService.getAllProducts().subscribe({
      next: (response) => {
        this.productsSubject.next(response.products || []);
      },
      error: (error) => {
        console.error('Error loading initial data:', error);
        this.productsSubject.next([]);
      }
    });
  }

  // ✅ إضافة فورية
  addProduct(product: ProductDto): void {
    const currentProducts = this.productsSubject.value;
    this.productsSubject.next([product, ...currentProducts]);
  }

  // ✅ تحديث فوري مع CDR
  updateProduct(updatedProduct: ProductDto): void {
    const currentProducts = this.productsSubject.value;
    const updatedProducts = currentProducts.map(p => 
      p.id === updatedProduct.id ? { ...updatedProduct } : p
    );
    this.productsSubject.next(updatedProducts);
  }

  // ✅ حذف فوري
  deleteProduct(productId: number): void {
    const currentProducts = this.productsSubject.value;
    const filteredProducts = currentProducts.filter(p => p.id !== productId);
    this.productsSubject.next(filteredProducts);
  }

  // ✅ تحديث الصور فوري
  updateProductImages(productId: number, images: any[]): void {
    const currentProducts = this.productsSubject.value;
    const updatedProducts = currentProducts.map(p => {
      if (p.id === productId) {
        const primaryImage = images.find(img => img.isPrimary);
        return { 
          ...p, 
          images: [...images], // ✅ نسخة جديدة علشان التحديث يشتغل
          imageUrl: primaryImage?.imageUrl || images[0]?.imageUrl || p.imageUrl
        };
      }
      return p;
    });
    this.productsSubject.next(updatedProducts);
  }

  public isSyncing$ = new BehaviorSubject<boolean>(false);


  // ✅ جلب البيانات من السيرفر وبثها لجميع المشتركين
  refreshData(): void {
    if (this.isSyncing$.value) {
        console.log('DataSyncService: Sync already in progress, skipping.');
        return;
    }
    
    this.isSyncing$.next(true); // بدء التحميل
    
    // استخدام ProductService لجلب جميع المنتجات
    this.productService.getAllProducts().pipe(
      // ProductService يعيد { products: ProductDto[] }، لذا يجب استخراج المصفوفة
      map(response => response.products), 
      // Tap للمراجعة في الكونسول
      tap(products => {
        console.log(`DataSyncService: Fetched ${products.length} total products.`);
      }),
      // معالجة الخطأ لمنع الـ Observable من التوقف
      catchError(error => {
        console.error('DataSyncService: Failed to fetch products.', error);
        // عند الفشل، يمكن بث مصفوفة فارغة أو القيمة الحالية
        return of(this.productsSubject.value); 
      })
    ).subscribe({
      next: (products) => {
        // بث المنتجات الجديدة للمشتركين (بما فيهم SmartphonesComponent)
        this.productsSubject.next(products);
      },
      error: () => {
        // الخطأ تم معالجته بالفعل في catchError، لذا لن يصل إلى هنا
      },
      complete: () => {
        this.isSyncing$.next(false); // انتهاء التحميل
        console.log('DataSyncService: Data sync completed.');
      }
    });
  }

  getCurrentProducts(): ProductDto[] {
    return this.productsSubject.value;
  }
}