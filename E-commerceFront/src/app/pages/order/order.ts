import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { OrderDto, OrderService } from '../../core/services/order-service';
import { jwtDecode } from 'jwt-decode';

type OrderStatus = 'Pending' | 'Processing' | 'Shipped' | 'Delivered' | 'Cancelled';

interface SidebarItem {
  label: string;
  link: string;
  category: 'Manage' | 'History' | 'Wishlist';
}

@Component({
  selector: 'app-order',
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './order.html',
  styleUrl: './order.scss'
})
export class Order implements OnInit {
  private orderService = inject(OrderService);
  private toastr = inject(ToastrService);
  private cdr = inject(ChangeDetectorRef)
  userName: string = '';
  userOrders: OrderDto[] = [];
  isLoading = false;

  sidebarItems: SidebarItem[] = [
    { label: 'My Profile', link: '/myProfile', category: 'Manage' },
    { label: 'Wishlist', link: '/WishList', category: 'Wishlist' },
  ];

  ngOnInit(): void {
    this.loadUserOrders();
    this.loadUserName();
  }

   loadUserName(): void {
    const token = localStorage.getItem('accessToken');
    console.log('🔍 Token found:', !!token);
    
    if (token) {
      try {
        const decoded: any = jwtDecode(token);
        console.log('🔍 Decoded token:', decoded);
        
        // ✅ Try multiple possible claim names
        const possibleClaims = [
          'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name',
        ];
        
        for (const claim of possibleClaims) {
          if (decoded[claim]) {
            this.userName = decoded[claim];
            console.log('✅ Found username in claim:', claim, 'Value:', this.userName);
            break;
          }
        }
        
        // ✅ If no username found, use fallback
        if (!this.userName) {
          this.userName = 'Customer';
          console.log('⚠️ No username found in token, using fallback');
        }
        
        // ✅ Force UI update
        this.cdr.detectChanges();
        console.log('✅ Username set to:', this.userName);
        
      } catch (error) {
        console.error('❌ Error decoding token:', error);
        this.userName = 'Customer';
        this.cdr.detectChanges();
      }
    } else {
      console.warn('❌ No token found in localStorage');
      this.userName = 'Customer';
      this.cdr.detectChanges();
    }
  }

  loadUserOrders(): void {
    this.isLoading = true;
    
    this.orderService.getUserOrders().subscribe({
      next: (response) => {
        this.userOrders = response.orders;
        this.isLoading = false;
        console.log('✅ Orders loaded:', this.userOrders);
      },
      error: (error) => {
        console.error('❌ Error loading orders:', error);
        this.toastr.error('Failed to load orders');
        this.isLoading = false;
      }
    });
  }

  // ✅ Get order status with proper typing
  getOrderStatus(order: OrderDto): OrderStatus {
    return order.status as OrderStatus;
  }

  // ✅ Get status color for each stage
  getStatusColor(status: OrderStatus, order: OrderDto): string {
    const currentStatus = this.getOrderStatus(order);
    
    // Status progression: Pending -> Processing -> Shipped -> Delivered
    const statusOrder: OrderStatus[] = ['Pending', 'Processing', 'Shipped', 'Delivered'];
    const currentIndex = statusOrder.indexOf(currentStatus);
    const checkIndex = statusOrder.indexOf(status);

    // If cancelled, show all red
    if (currentStatus === 'Cancelled') {
      return '#E54C4C'; // Red
    }

    // Green if completed, Yellow if current, Gray if pending
    if (checkIndex < currentIndex) {
      return '#40A944'; // Green (completed)
    } else if (checkIndex === currentIndex) {
      return '#FFC833'; // Yellow (current)
    } else {
      return '#E5E5E5'; // Gray (not reached yet)
    }
  }

  // ✅ Calculate expected delivery date
  getExpectedDeliveryDate(order: OrderDto): string {
    const orderDate = new Date(order.orderDate);
    
    switch (order.status) {
      case 'Delivered':
        return 'Delivered ✅';
      
      case 'Cancelled':
        return 'Cancelled ❌';
      
      case 'Shipped':
        // Shipped: يوصل في خلال 3-5 أيام
        const shippedDate = new Date(orderDate);
        // shippedDate.setDate(shippedDate.getDate() + 5);
        return `Expected: ${this.formatDate(shippedDate)} 🚚`;
      
      case 'Processing':
        // Processing: 2 أيام تجهيز + 5 أيام شحن = 7 أيام
        const processingDate = new Date(orderDate);
        // processingDate.setDate(processingDate.getDate() + 7);
        return `Expected: ${this.formatDate(processingDate)} ⚙️`;
      
      case 'Pending':
      default:
        // Pending: 1 يوم تأكيد + 2 أيام تجهيز + 5 أيام شحن = 8 أيام
        const pendingDate = new Date(orderDate);
        // pendingDate.setDate(pendingDate.getDate() + 8);
        return `Expected: ${this.formatDate(pendingDate)} 📦`;
    }
  }

  // ✅ Format date to readable string
  formatDate(date: Date | string): string {
    const d = new Date(date);
    return d.toLocaleDateString('en-US', { 
      year: 'numeric', 
      month: 'short', 
      day: 'numeric' 
    });
  }

  // ✅ Get first product image (after backend update)
  getFirstProductImage(order: OrderDto): string {
    if (order.items && order.items.length > 0) {
      // ✅ Now imageUrl will come from backend in OrderItemDto
      return (order.items[0] as any).imageUrl || 'assets/images/placeholder-product.jpg';
    }
    return 'assets/images/placeholder-product.jpg';
  }

  // ✅ Get products summary
  getProductsSummary(order: OrderDto): string {
    if (!order.items || order.items.length === 0) {
      return 'No items';
    }
    
    const firstProduct = order.items[0].productName;
    const remainingCount = order.items.length - 1;
    
    if (remainingCount > 0) {
      return `${firstProduct} +${remainingCount} more`;
    }
    
    return firstProduct;
  }

  // ✅ Get status badge class
  getStatusBadgeClass(status: string): string {
    switch (status) {
      case 'Delivered': return 'status-delivered';
      case 'Shipped': return 'status-shipped';
      case 'Processing': return 'status-processing';
      case 'Cancelled': return 'status-cancelled';
      default: return 'status-pending';
    }
  }

  // ✅ Cancel order
  cancelOrder(orderId: number): void {
    if (confirm('Are you sure you want to cancel this order?')) {
      this.orderService.cancelOrder(orderId).subscribe({
        next: (response) => {
          this.toastr.success(response.message);
          this.loadUserOrders(); // Reload orders
        },
        error: (error) => {
          console.error('Error cancelling order:', error);
          this.toastr.error('Failed to cancel order');
        }
      });
    }
  }

}