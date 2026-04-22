import { CommonModule } from '@angular/common';
import {
  Component,
  OnInit,
  HostListener,
  NgZone,
  ChangeDetectorRef,
} from '@angular/core'; // 💡 إضافة HostListener
import { Router, RouterLink, RouterLinkActive } from '@angular/router';
import { jwtDecode } from 'jwt-decode';
import { Auth } from '../../core/services/auth';
import { ToastrService } from 'ngx-toastr';
import { TokenServices } from '../../core/browser/TokenServices';

@Component({
  selector: 'app-navbar',
  imports: [CommonModule, RouterLink, RouterLinkActive],
  templateUrl: './navbar.html',
  styleUrl: './navbar.scss',
})
export class Navbar implements OnInit {
  tickerMessage =
    'Summer Sale For All Swim Suits And Free Express Delivery- OFF 50%!! Shop Now';
  isMobileSearchVisible = false;
  isMobileMenuOpen = false;

  constructor(
    private auth: Auth,
    private tostar: ToastrService,
    private ngZone: NgZone,
    private cdr: ChangeDetectorRef,
    private router:Router,
    private tokenService:TokenServices
  ) {}

  ngOnInit(): void {
        setTimeout(() => {
        this.cdr.detectChanges();
    });
  }

  @HostListener('document:keydown.escape', ['$event'])
  handleEscapeKey(event: Event): void {
    const keyboardEvent = event as KeyboardEvent; // تحويل الحدث إلى KeyboardEvent
    if (keyboardEvent.key === 'Escape' && this.isMobileMenuOpen) {
      this.closeMobileMenu();
    }
  }

  toggleMobileSearch(): void {
    this.isMobileSearchVisible = !this.isMobileSearchVisible;
    if (this.isMobileSearchVisible) {
      this.closeMobileMenu(); // إغلاق القائمة عند فتح البحث
    }
  }

  toggleMobileMenu(): void {
    this.isMobileMenuOpen = !this.isMobileMenuOpen;
    if (this.isMobileMenuOpen) {
      this.isMobileSearchVisible = false; // إغلاق البحث عند فتح القائمة
    }
  }

  closeMobileMenu(): void {
    this.isMobileMenuOpen = false;
  }
  roles(): boolean {
    const roleClaim =
      'http://schemas.microsoft.com/ws/2008/06/identity/claims/role';
    const accessToken: any = this.auth.getAccessToken();

    if (
      !accessToken ||
      typeof accessToken !== 'string' ||
      accessToken.trim() === ''
    ) {
      return false;
    }

    try {
      const decoded = jwtDecode<{ [key: string]: any }>(accessToken);
      const role = decoded[roleClaim];
      return role === 'Admin';
    } catch (error) {
      console.error('❌ Error decoding token:', error);
      return false;
    }
  }
  get isAccess(): boolean {
    return !!this.auth.getAccessToken();
  }
  logout(): void {
    this.auth.logout().subscribe({
      next: (res) => {
        setTimeout(() => {
          this.ngZone.run(() => {
            this.cdr.detectChanges();
          });
        }, 0);

        this.auth.removeAccessToken();
        this.tokenService.clearAccessToken();
        this.router.navigate(['/login']);
        this.tostar.success('You have successfully logged out.');
      },
      error: () => {
        this.tostar.error('Logout failed');
      },
    });
  }
   isDropdownOpen = false;


  toggleDropdown() {
    this.isDropdownOpen = !this.isDropdownOpen;
  }

  @HostListener('document:click', ['$event'])
  onDocumentClick(event: MouseEvent) {
    const target = event.target as HTMLElement;
    if (!target.closest('.user-dropdown-container')) {
      this.isDropdownOpen = false;
    }
  }

  navigateToWishlist() {
    this.router.navigate(['/WishList']);
    this.isDropdownOpen = false;
  }

  navigateToCart() {
    this.router.navigate(['/cart']);
    this.isDropdownOpen = false;
  }

  navigateToMyAccount() {
    this.router.navigate(['/myProfile']);
    this.isDropdownOpen = false;
  }
}
