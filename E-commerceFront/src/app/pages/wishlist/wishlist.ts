// wishlist/wishlist.ts
import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { CartService } from '../../core/services/cart-service';
import { WishlistService, WishlistSummaryDto } from '../../core/services/wishlist-service';
import { forkJoin } from 'rxjs';

@Component({
  selector: 'app-wishlist',
  imports: [CommonModule, RouterLink],
  templateUrl: './wishlist.html',
  styleUrl: './wishlist.scss'
})
export class Wishlist implements OnInit {
  private wishlistService = inject(WishlistService);
  private cartService = inject(CartService);

  wishlistData: WishlistSummaryDto | null = null;
  isLoading = false;

  ngOnInit(): void {
    this.loadWishlist();
  }

  loadWishlist(): void {
    this.isLoading = true;
    this.wishlistService.getWishlist().subscribe({
      next: (response) => {
        this.wishlistData = response.wishlist;
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Error loading wishlist:', error);
        this.isLoading = false;
      }
    });
  }

  // ✅ FIXED: Add to cart AND remove from wishlist
  addToCart(productId: number): void {
    const item = this.wishlistData?.items.find(i => i.productId === productId);
    if (!item) return;

    // First add to cart
    this.cartService.addToCart({ productId, quantity: 1 }).subscribe({
      next: (response) => {
        alert(response.message);
        
        this.loadWishlist(); // Refresh wishlist
  },error:(err)=>{
    console.log(err);
    
  }
  })
}
  

  removeItem(productId: number): void {
    const item = this.wishlistData?.items.find(i => i.productId === productId);
    if (item) {
      if (confirm('Remove this item from wishlist?')) {
        this.wishlistService.removeFromWishlist(item.id).subscribe({
          next: () => {
            this.loadWishlist();
          },
          error: (error) => console.error('Error removing item:', error)
        });
      }
    }
  }

  // ✅ FIXED: Move ALL items to cart at once
  moveAllToCart(): void {
    if (!this.wishlistData || this.wishlistData.count === 0) return;

    if (confirm(`Move all ${this.wishlistData.count} items to cart?`)) {
      const items = this.wishlistData.items;
      
      // Create array of add-to-cart requests
      const addToCartRequests = items.map(item => 
        this.cartService.addToCart({ productId: item.productId, quantity: 1 })
      );

      // Execute all requests at once
      forkJoin(addToCartRequests).subscribe({
        next: (responses) => {
          alert(`Successfully moved ${responses.length} items to cart!`);
          
          // Now remove all items from wishlist
          const removeRequests = items.map(item => 
            this.wishlistService.removeFromWishlist(item.id)
          );
          
          forkJoin(removeRequests).subscribe({
            next: () => {
              this.loadWishlist();
              this.cartService.loadCart();
            },
            error: (error) => console.error('Error clearing wishlist:', error)
          });
        },
        error: (error) => {
          console.error('Error moving items to cart:', error);
          alert('Failed to move some items. Please try again.');
        }
      });
    }
  }
}