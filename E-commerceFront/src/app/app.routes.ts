import { Routes } from '@angular/router';
import { notReturnLoginGuard } from './core/guard/not-return-login-guard';
import { authGuard } from './core/guard/auth-guard';
import { dashboardGuard } from './core/guard/dashboard-guard';

export const routes: Routes = [
  { path: '', redirectTo: 'Home', title: 'Home', pathMatch: 'full' },
  {
    path: 'Home',
    title: 'Home',
    loadComponent: () => import('../app/pages/home/home').then((c) => c.Home),
  },
  {
    path: 'product-view/:id',
    title: 'Product View',
    loadComponent: () => import('../app/pages/view/view').then((c) => c.View),
  },
  {
    path: 'SmartPhones',
    title: 'SmartPhones',
    loadComponent: () =>
      import('../app/pages/categories/smartphones/smartphones').then(
        (c) => c.Smartphones
      ),
  },
  {
    path: 'Tablets',
    title: 'Tablets',
    loadComponent: () =>
      import('../app/pages/categories/tablets/tablets').then((c) => c.Tablets),
  },
  {
    path: 'Laptops',
    title: 'Laptops',
    loadComponent: () =>
      import('../app/pages/categories/laptops/laptops').then((c) => c.Laptops),
  },
  {
    path: 'Gaming',
    title: 'Gaming',
    loadComponent: () =>
      import('../app/pages/categories/gaming/gaming').then((c) => c.Gaming),
  },
  {
    path: 'SmartWatches',
    title: 'SmartWatches',
    loadComponent: () =>
      import('../app/pages/categories/smart-watches/smart-watches').then(
        (c) => c.SmartWatches
      ),
  },
  {
    path: 'HeadPhones',
    title: 'HeadPhones',
    loadComponent: () =>
      import('../app/pages/categories/headphones/headphones').then(
        (c) => c.Headphones
      ),
  },

  {
    path: 'Contact',
    title: 'Contact',
    loadComponent: () =>
      import('../app/pages/contact/contact').then((c) => c.Contact),
    canActivate: [authGuard],
  },
  {
    path: 'About',
    title: 'About',
    loadComponent: () =>
      import('../app/pages/about/about').then((c) => c.About),
  },
  {
    path: 'Products',
    title: 'Products',
    loadComponent: () =>
      import('../app/pages/products/products').then((c) => c.Products),
  },
  {
    path: 'Product/:id',
    title: 'Product',
    loadComponent: () =>
      import('../app/pages/products/product/product').then((c) => c.Product),
  },
  {
    path: 'login',
    title: 'Login',
    loadComponent: () =>
      import('../app/pages/auth/login/login').then((c) => c.Login),
    canActivate: [notReturnLoginGuard],
  },
  {
    path: 'register',
    title: 'Register',
    loadComponent: () =>
      import('../app/pages/auth/register/register').then((c) => c.Register),
    canActivate: [notReturnLoginGuard],
  },
  {
    path: 'myProfile',
    title: 'MyProfile',
    loadComponent: () =>
      import('../app/pages/auth/myprofile/myprofile').then((c) => c.Myprofile),
  },
  {
    path: 'Order',
    title: 'Order',
    loadComponent: () =>
      import('../app/pages/order/order').then((c) => c.Order),
    canActivate: [authGuard],
  },
  {
    path: 'cart',
    title: 'Cart',
    loadComponent: () => import('../app/pages/cart/cart').then((c) => c.Cart),
    canActivate: [authGuard],
  },
  {
    path: 'WishList',
    title: 'WishList',
    loadComponent: () =>
      import('../app/pages/wishlist/wishlist').then((c) => c.Wishlist),
  },
  // Admin Dashboard Routes
  {
    path: 'admin',
    loadComponent: () =>
      import('../app/pages/dashboard/admin-dashboard/admin-dashboard').then(
        (c) => c.AdminDashboard
      ),
    title: 'Admin Dashboard',

    canMatch: [dashboardGuard],
    children: [
      {
        path: 'products/create',
        title: 'Create Product',
        loadComponent: () =>
          import('../app/pages/dashboard/product-form/product-form').then(
            (c) => c.ProductForm
          ),
      },
      {
        path: 'products/edit/:id',
        title: 'Edit Product',
        loadComponent: () =>
          import('../app/pages/dashboard/product-form/product-form').then(
            (c) => c.ProductForm
          ),
      },

      {
        path: 'categories',
        title: 'All Categories',
        loadComponent: () =>
          import('../app/pages/dashboard/all-category/all-category').then(
            (c) => c.AllCategory
          ),
      },
      {
        path: 'category/create',
        title: 'Create Category',
        loadComponent: () =>
          import('../app/pages/dashboard/category-form/category-form').then(
            (c) => c.CategoryForm
          ),
      },
      {
        path: 'categories/edit/:id',
        title: 'Edit Category',
        loadComponent: () =>
          import('../app/pages/dashboard/category-form/category-form').then(
            (c) => c.CategoryForm
          ),
      },
      // {
      //   path: 'orders',
      //   title: 'Manage Orders',
      //   loadComponent: () =>
      //     import('../app/pages/order/order').then((c) => c.Order),
      // },
      {
        path: 'coupon-management',
        title: 'Manage coupon',
        loadComponent: () =>
          import('./pages/dashboard/coupon-management/coupon-management').then((c) => c.CouponManagementComponent),
      },
      {
        path: 'settings',
        title: 'Settings',
        loadComponent: () =>
          import('../app/pages/dashboard/settings/settings').then(
            (c) => c.Settings
          ),
      },
    ],
  },
  {
    path: 'CheckOut',
    title: 'CheckOut',
    loadComponent: () =>
      import('../app/pages/checkout/checkout').then((c) => c.Checkout),
    canActivate: [authGuard],
  },
  {
    path: '**',
    title: 'NotFound',
    loadComponent: () =>
      import('../app/layout/not-found/not-found').then((c) => c.NotFound),
  },
];
