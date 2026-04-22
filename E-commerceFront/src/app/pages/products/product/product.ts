import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';

interface Review {
  user: string;
  date: Date;
  rating: number;
  comment: string;
}

interface ProductImage {
  src: string;
  alt: string;
}

@Component({
  selector: 'app-product-detail',
  templateUrl: './product.html',
  styleUrls: ['./product.scss'],
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule]
})
export class Product implements OnInit {
  constructor(private cdr:ChangeDetectorRef){}
  productPrice: number = 899.99;
  quantity: number = 1;
  totalPrice: number = this.productPrice;

  productImages: ProductImage[] = [
    { src: 'images/Hero1.webp', alt: 'Xiaomi 14 Ultra Front' },
    { src: 'images/Hero2.webp', alt: 'Xiaomi 14 Ultra Back' },
    { src: 'images/Hero2.webp', alt: 'Xiaomi 14 Ultra Side' },
    { src: 'images/Hero2.webp', alt: 'Xiaomi 14 Ultra Camera' }
  ];
  
  selectedImageIndex: number = 0;
  isImageChanging: boolean = false;

  isReviewsPopupOpen: boolean = false;
  
  allReviews: Review[] = [
    { user: 'Ahmed F.', date: new Date('2024-09-15'), rating: 5, comment: 'هاتف خرافي بكاميرا لايكا مذهلة. يستحق كل سنت.' },
    { user: 'Sara M.', date: new Date('2024-09-20'), rating: 4, comment: 'أداء ممتاز وسريع جداً، لكن السعر مرتفع قليلاً.' },
    { user: 'Kareem T.', date: new Date('2024-10-01'), rating: 4.5, comment: 'شاشة رائعة وبطارية تدوم طويلاً، أفضل هاتف من Xiaomi حتى الآن.' },
    { user: 'Lina H.', date: new Date('2024-10-05'), rating: 5, comment: 'الكاميرا خرافية. أنصح به بشدة لمن يحب التصوير.' },
    { user: 'Tariq A.', date: new Date('2024-10-10'), rating: 3, comment: 'جيد، لكن أتمنى أن يكون تحديث السوفت وير أفضل.' }
  ];
  
  newReview: { rating: number; comment: string; user: string } = {
    rating: 0,
    comment: '',
    user: 'Guest User'
  };


  ngOnInit(): void {
    this.calculateTotalPrice();
  }

  // Gallery Methods - مع تأثير Fade
  selectImage(index: number): void {
    if (index !== this.selectedImageIndex && !this.isImageChanging) {
      this.isImageChanging = true;
      
      this.selectedImageIndex = index;
        this.isImageChanging = false;
    }
  }

  // Quantity Methods
  updateQuantity(change: number): void {
    const newQuantity = this.quantity + change;
    if (newQuantity >= 1 && newQuantity <= 10) {
      this.quantity = newQuantity;
      this.calculateTotalPrice();
    }
  }

  calculateTotalPrice(): void {
    this.totalPrice = this.productPrice * this.quantity;
  }

  // Reviews Methods
  openReviewsPopup(): void {
    this.isReviewsPopupOpen = true;
    document.body.style.overflow = 'hidden'; // منع التمرير
  }

  closeReviewsPopup(): void {
    this.isReviewsPopupOpen = false;
    document.body.style.overflow = 'auto';
    this.resetReviewForm();
  }

  resetReviewForm(): void {
    this.newReview = { rating: 0, comment: '', user: 'Guest User' };
  }

  submitReview(): void {
    if (this.newReview.comment.trim() && this.newReview.rating > 0) {
      const submittedReview: Review = {
        user: this.newReview.user,
        date: new Date(),
        rating: this.newReview.rating,
        comment: this.newReview.comment
      };
      
      this.allReviews.unshift(submittedReview);
      this.closeReviewsPopup();
      
      // يمكن استبدال alert بـ toast notification
      alert('✅ تم إرسال مراجعتك بنجاح! شكراً لك.');
    } else {
      alert('⚠️ الرجاء إدخال التقييم والتعليق.');
    }
  }
  
  // Rating Stars Helper
  getRatingStars(rating: number): string[] {
    const fullStars = Math.floor(rating);
    const halfStar = rating % 1 >= 0.5;
    const emptyStars = 5 - fullStars - (halfStar ? 1 : 0);
    
    let stars: string[] = [];
    for (let i = 0; i < fullStars; i++) { stars.push('full'); }
    if (halfStar) { stars.push('half'); }
    for (let i = 0; i < emptyStars; i++) { stars.push('empty'); }
    return stars;
  }
}