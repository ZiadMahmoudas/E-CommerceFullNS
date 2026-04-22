// checkout.component.ts - COMPLETE FIXED VERSION
import {
  Component,
  OnInit,
  OnDestroy,
  ViewChild,
  ElementRef,
  ChangeDetectorRef,
} from '@angular/core';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Subscription } from 'rxjs';
import {
  loadStripe,
  Stripe,
  StripeElements,
  StripeCardElement,
} from '@stripe/stripe-js';

import { CartItemDto, CartService, CartSummaryDto } from '../../core/services/cart-service';
import { CouponService, ValidateCouponDto } from '../../core/services/coupon-service';
import { AddressService, Address, CreateAddressDto } from '../../core/services/address-service';
import {
  PaymentService,
  CreatePaymentDto,
  VodafoneCashRequestDto,
  VodafoneCashVerifyDto,
} from '../../core/services/payment-service';
import { environment } from '../../core/environment/environment.dev';
import { CreateOrderDto, OrderService } from '../../core/services/order-service';

// ✅ Google Pay Types
declare const google: any;
declare const paypal: any;

export interface PaymentInfo {
  paymentMethod: 'creditCard' | 'debitCard' | 'paypal' | 'vodafoneCash' | 'googlePay' | '';
  cardName: string;
  cardNumber: string;
  expiration: string;
  cvv: string;
  vodafoneNumber: string;
  vodafoneOTP: string;
}

export interface BillingAddress {
  firstName: string;
  lastName: string;
  email: string;
  phoneNumber: string;
  streetAddress: string;
  apartment: string;
  city: string;
  country: string;
  zipCode: string;
}

@Component({
  selector: 'app-checkout',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './checkout.html',
  styleUrls: ['./checkout.scss'],
})
export class Checkout implements OnInit, OnDestroy {
  @ViewChild('cardElement') cardElementRef!: ElementRef;
  @ViewChild('paypalButton') paypalButton!: ElementRef;
  @ViewChild('googlePayButton') googlePayButton!: ElementRef;

  // Payment State
  paymentInfo: PaymentInfo = {
    paymentMethod: '',
    cardName: '',
    cardNumber: '',
    expiration: '',
    cvv: '',
    vodafoneNumber: '',
    vodafoneOTP: '',
  };

  // Stripe
  private stripe: Stripe | null = null;
  private cardElement: StripeCardElement | null = null;
  private elements: StripeElements | null = null;
  stripeLoaded: boolean = false;

  // PayPal
  paypalLoaded: boolean = false;

  // ✅ Google Pay
  private paymentsClient: any;
  googlePayLoaded: boolean = false;
  private googlePayToken: string = '';

  // Cart & Billing
  billingAddress: BillingAddress = {
    firstName: '',
    lastName: '',
    email: '',
    phoneNumber: '',
    streetAddress: '',
    apartment: '',
    city: '',
    country: '',
    zipCode: '',
  };

  cartData: CartSummaryDto | null = null;
  cartItems: CartItemDto[] = [];
  subtotal: number = 0;
  shippingCost: number = 0;
  total: number = 0;

  // Address Management
  userAddresses: Address[] = [];
  selectedAddressId: number | null = null;
  showAddressForm: boolean = false;
  saveAddress: boolean = false;
  isDefaultAddress: boolean = false;

  // Promo Code
  promoCode: string = '';
  promoDiscount: number = 0;
  promoMessage: string = '';
  promoMessageType: 'success' | 'error' | '' = '';
  isApplyingPromo: boolean = false;

  // Payment State
  isProcessingPayment: boolean = false;
  paymentError: string = '';
  showVodafoneOTP: boolean = false;
  vodafonePaymentId: number = 0;

  private cartSubscription: Subscription = new Subscription();

  constructor(
    private cartService: CartService,
    private addressService: AddressService,
    private router: Router,
    private couponService: CouponService,
    private paymentService: PaymentService,
    private orderService: OrderService,
    private cdr: ChangeDetectorRef
  ) {}

  async ngOnInit(): Promise<void> {
    this.cartSubscription = this.cartService.cart$.subscribe((cart) => {
      setTimeout(() => {
        this.cartData = cart;
        if (cart) {
          this.cartItems = cart.items;
          this.subtotal = cart.subtotal;
          this.shippingCost = cart.shippingCost;
          this.total = cart.total;
        }
        this.cdr.detectChanges();
      }, 0);
    });

    this.cartService.getCart().subscribe();
    this.loadUserAddresses();
    await this.loadStripeJS();
    await this.initGooglePay();
    await this.loadPayPalSDK();
  }

  ngOnDestroy(): void {
    this.cartSubscription.unsubscribe();
    if (this.cardElement) {
      this.cardElement.destroy();
    }
  }

  // ==================== GOOGLE PAY ====================
  private async initGooglePay(): Promise<void> {
    try {
      await this.loadGooglePaySDK();
      
      if (typeof google === 'undefined') {
        console.error('❌ Google Pay SDK not loaded');
        return;
      }

      this.paymentsClient = new google.payments.api.PaymentsClient({
        environment: 'TEST',
      });

      const isReadyToPayRequest = {
        apiVersion: 2,
        apiVersionMinor: 0,
        allowedPaymentMethods: [
          {
            type: 'CARD',
            parameters: {
              allowedAuthMethods: ['PAN_ONLY', 'CRYPTOGRAM_3DS'],
              allowedCardNetworks: ['MASTERCARD', 'VISA'],
            },
          },
        ],
      };

      const response = await this.paymentsClient.isReadyToPay(isReadyToPayRequest);

      if (response.result) {
        this.googlePayLoaded = true;
        console.log('✅ Google Pay ready');
      }
    } catch (error) {
      console.error('❌ Google Pay init error:', error);
    }
  }

  private loadGooglePaySDK(): Promise<void> {
    return new Promise((resolve, reject) => {
      if (typeof google !== 'undefined' && google.payments) {
        resolve();
        return;
      }

      const existingScript = document.querySelector('script[src="https://pay.google.com/gp/p/js/pay.js"]');
      if (existingScript) {
        setTimeout(() => {
          if (typeof google !== 'undefined' && google.payments) {
            resolve();
          } else {
            reject(new Error('Google Pay SDK failed to load'));
          }
        }, 1000);
        return;
      }

      const script = document.createElement('script');
      script.src = 'https://pay.google.com/gp/p/js/pay.js';
      script.async = true;
      script.onload = () => {
        setTimeout(() => {
          if (typeof google !== 'undefined' && google.payments) {
            resolve();
          } else {
            reject(new Error('Google Pay SDK failed to load'));
          }
        }, 1000);
      };
      script.onerror = () => reject(new Error('Failed to load Google Pay SDK'));
      
      document.head.appendChild(script);
    });
  }

  private renderGooglePayButton(): void {
    if (!this.googlePayButton?.nativeElement || !this.paymentsClient) {
      console.warn('⚠️ Google Pay button or client not ready');
      return;
    }

    try {
      this.googlePayButton.nativeElement.innerHTML = '';

      const button = this.paymentsClient.createButton({
        onClick: () => this.handleGooglePayClick(),
        buttonColor: 'default',
        buttonType: 'pay',
        buttonSizeMode: 'fill',
      });

      this.googlePayButton.nativeElement.appendChild(button);
      console.log('✅ Google Pay button rendered');
    } catch (error) {
      console.error('❌ Google Pay button error:', error);
    }
  }

  private async handleGooglePayClick(): Promise<void> {
    this.isProcessingPayment = true;
    this.paymentError = '';

    try {
      const paymentDataRequest = {
        apiVersion: 2,
        apiVersionMinor: 0,
        allowedPaymentMethods: [
          {
            type: 'CARD',
            parameters: {
              allowedAuthMethods: ['PAN_ONLY', 'CRYPTOGRAM_3DS'],
              allowedCardNetworks: ['MASTERCARD', 'VISA'],
            },
            tokenizationSpecification: {
              type: 'PAYMENT_GATEWAY',
              parameters: {
                gateway: 'stripe',
                'stripe:version': '2020-08-27',
                'stripe:publishableKey': environment.stripePublishableKey,
              },
            },
          },
        ],
        merchantInfo: {
          merchantId: 'BCR2DN4T26S5TMRV',
          merchantName: 'Your Store',
        },
        transactionInfo: {
          totalPriceStatus: 'FINAL',
          totalPrice: this.total.toFixed(2),
          currencyCode: 'USD',
          countryCode: 'US',
        },
      };

      const paymentData = await this.paymentsClient.loadPaymentData(paymentDataRequest);
      const paymentMethodData = JSON.parse(paymentData.paymentMethodData.tokenizationData.token);
      this.googlePayToken = paymentMethodData.id;

      console.log('✅ Google Pay token received:', this.googlePayToken);
      await this.createOrderAndProcessPayment();
    } catch (error: any) {
      console.error('❌ Google Pay error:', error);
      this.paymentError = error.statusMessage || 'Google Pay payment cancelled';
      this.isProcessingPayment = false;
    }
  }

  // ==================== STRIPE ====================
  private async loadStripeJS(): Promise<void> {
    try {
      this.stripe = await loadStripe(environment.stripePublishableKey);
      if (this.stripe) {
        this.stripeLoaded = true;
        console.log('✅ Stripe loaded');
      }
    } catch (error) {
      console.error('❌ Stripe load error:', error);
      this.paymentError = 'Failed to load Stripe';
    }
  }

  private mountStripeCardElement(): void {
    if (!this.stripe || !this.cardElementRef?.nativeElement) {
      console.warn('❌ Stripe or card element not ready');
      return;
    }

    try {
      if (this.cardElement) {
        this.cardElement.destroy();
      }

      this.elements = this.stripe.elements();
      
      this.cardElement = this.elements.create('card', {
        style: {
          base: {
            fontSize: '16px',
            color: '#32325d',
            fontFamily: '"Helvetica Neue", Helvetica, sans-serif',
            '::placeholder': {
              color: '#aab7c4'
            },
          },
          invalid: {
            color: '#fa755a',
            iconColor: '#fa755a'
          }
        }
      });
      
      this.cardElement.mount(this.cardElementRef.nativeElement);
      
      // ✅ إصلاح حجم الـ iframe
      setTimeout(() => {
        this.fixStripeIframeSize();
      }, 500);
      
      console.log('✅ Stripe Card mounted successfully');
    } catch (error) {
      console.error('❌ Stripe mount error:', error);
    }
  }

  private fixStripeIframeSize(): void {
    if (!this.cardElementRef) return;
    
    const container = this.cardElementRef.nativeElement;
    
    // ✅ الحل السحري لتثبيت العرض
    const allElements = container.querySelectorAll('*');
    
    allElements.forEach((element: HTMLElement) => {
      element.style.width = '100%';
      element.style.minWidth = '100%';
      element.style.maxWidth = '100%';
      
      if (element.tagName === 'IFRAME') {
        element.style.width = '100%';
        element.style.minWidth = '100%';
        element.style.height = '40px';
        element.style.border = 'none';
      }
    });
    
    console.log('✅ Stripe iframe size fixed');
  }

  // ==================== PAYPAL ====================
  private loadPayPalSDK(): Promise<void> {
    return new Promise((resolve, reject) => {
      if (typeof paypal !== 'undefined') {
        this.paypalLoaded = true;
        resolve();
        return;
      }

      const existingScript = document.querySelector('script[src*="paypal.com/sdk/js"]');
      if (existingScript) {
        setTimeout(() => {
          if (typeof paypal !== 'undefined') {
            this.paypalLoaded = true;
            resolve();
          } else {
            reject(new Error('PayPal SDK failed to load'));
          }
        }, 1000);
        return;
      }

      const script = document.createElement('script');
      script.src = `https://www.paypal.com/sdk/js?client-id=${environment.paypalClientId}&currency=USD`;
      script.async = true;
      script.onload = () => {
        setTimeout(() => {
          if (typeof paypal !== 'undefined') {
            this.paypalLoaded = true;
            resolve();
          } else {
            reject(new Error('PayPal SDK failed to load'));
          }
        }, 1000);
      };
      script.onerror = () => reject(new Error('Failed to load PayPal SDK'));
      
      document.head.appendChild(script);
    });
  }

  private renderPayPalButton(): void {
    if (!this.paypalButton?.nativeElement || typeof paypal === 'undefined') {
      console.warn('⚠️ PayPal button or SDK not ready');
      return;
    }

    try {
      this.paypalButton.nativeElement.innerHTML = '';

      paypal.Buttons({
        style: {
          layout: 'vertical',
          color: 'blue',
          shape: 'rect',
          label: 'paypal'
        },
        createOrder: (data: any, actions: any) => {
          return actions.order.create({
            purchase_units: [{
              amount: {
                value: this.total.toFixed(2),
                currency_code: 'USD'
              }
            }]
          });
        },
        onApprove: async (data: any, actions: any) => {
          this.isProcessingPayment = true;
          this.paymentError = '';

          try {
            const order = await actions.order.capture();
            await this.handlePayPalSuccess(order);
          } catch (error: any) {
            this.paymentError = 'PayPal payment failed';
            this.isProcessingPayment = false;
          }
        },
        onError: (err: any) => {
          console.error('❌ PayPal error:', err);
          this.paymentError = 'PayPal payment failed. Please try again.';
        }
      }).render(this.paypalButton.nativeElement);

      console.log('✅ PayPal button rendered');
    } catch (error) {
      console.error('❌ PayPal button error:', error);
    }
  }

  private async handlePayPalSuccess(order: any): Promise<void> {
    try {
      const orderDto: CreateOrderDto = {
        firstName: this.billingAddress.firstName,
        lastName: this.billingAddress.lastName,
        email: this.billingAddress.email,
        phoneNumber: this.billingAddress.phoneNumber,
        streetAddress: this.billingAddress.streetAddress,
        apartment: this.billingAddress.apartment,
        city: this.billingAddress.city,
        country: this.billingAddress.country,
        zipCode: this.billingAddress.zipCode,
        paymentMethod: 'paypal',
        promoCode: this.promoCode,
      };

      const orderResponse = await this.orderService.createOrder(orderDto).toPromise();

      if (!orderResponse || !orderResponse.order) {
        throw new Error('Failed to create order');
      }

      const orderId = orderResponse.order.id;

      const paymentDto: CreatePaymentDto = {
        orderId: orderId,
        method: 'paypal',
        amount: this.total,
        payPalOrderId: order.id,
      };

      const result = await this.paymentService.processPayment(paymentDto).toPromise();

      if (result?.payment) {
        this.completeOrder(result.payment, orderId);
      } else {
        throw new Error('Payment processing failed');
      }
    } catch (error: any) {
      this.paymentError = error?.message || 'PayPal payment failed';
      this.isProcessingPayment = false;
    }
  }

  // ==================== PAYMENT METHOD SELECTION ====================
  selectPaymentMethod(method: 'creditCard' | 'debitCard' | 'paypal' | 'vodafoneCash' | 'googlePay'): void {
    this.paymentInfo.paymentMethod = method;
    this.paymentError = '';
    this.showVodafoneOTP = false;

    setTimeout(() => {
      if (method === 'creditCard' || method === 'debitCard') {
        this.mountStripeCardElement();
      } else if (method === 'googlePay') {
        if (!this.googlePayLoaded) {
          this.initGooglePay();
        } else {
          this.renderGooglePayButton();
        }
      } else if (method === 'paypal') {
        if (!this.paypalLoaded) {
          this.loadPayPalSDK().then(() => this.renderPayPalButton());
        } else {
          this.renderPayPalButton();
        }
      }
      this.cdr.detectChanges();
    }, 100);
  }

  // ==================== CHECKOUT ====================
  async submitCheckout(): Promise<void> {
    if (!this.isFormValid()) {
      this.paymentError = 'Please fill all required fields';
      return;
    }

    if (!this.cartData || this.cartData.items.length === 0) {
      this.paymentError = 'Cart is empty';
      return;
    }

    await this.createOrderAndProcessPayment();
  }

  private async createOrderAndProcessPayment(): Promise<void> {
    this.isProcessingPayment = true;
    this.paymentError = '';

    try {
      const orderDto: CreateOrderDto = {
        firstName: this.billingAddress.firstName,
        lastName: this.billingAddress.lastName,
        email: this.billingAddress.email,
        phoneNumber: this.billingAddress.phoneNumber,
        streetAddress: this.billingAddress.streetAddress,
        apartment: this.billingAddress.apartment,
        city: this.billingAddress.city,
        country: this.billingAddress.country,
        zipCode: this.billingAddress.zipCode,
        paymentMethod: this.paymentInfo.paymentMethod,
        promoCode: this.promoCode,
      };

      console.log('📦 Creating order:', orderDto);

      const orderResponse = await this.orderService.createOrder(orderDto).toPromise();

      if (!orderResponse || !orderResponse.order) {
        throw new Error('Failed to create order');
      }

      console.log('✅ Order created:', orderResponse.order);

      const orderId = orderResponse.order.id;

      await this.processPaymentForOrder(orderId);
    } catch (error: any) {
      this.paymentError = error?.error?.message || error?.message || 'Order failed';
      console.error('❌ Order error:', error);
      this.isProcessingPayment = false;
    }
  }

  private async processPaymentForOrder(orderId: number): Promise<void> {
    try {
      switch (this.paymentInfo.paymentMethod) {
        case 'creditCard':
        case 'debitCard':
          await this.processStripePayment(orderId);
          break;
        case 'googlePay':
          await this.processGooglePayPayment(orderId);
          break;
        case 'vodafoneCash':
          await this.processVodafoneCashPayment(orderId);
          break;
        case 'paypal':
          console.log('PayPal handled by button');
          break;
      }
    } catch (error: any) {
      this.paymentError = error?.error?.message || error?.message || 'Payment failed';
      this.isProcessingPayment = false;
    }
  }

  // ✅ GOOGLE PAY PAYMENT
  private async processGooglePayPayment(orderId: number): Promise<void> {
    if (!this.googlePayToken) {
      throw new Error('Google Pay token missing');
    }

    console.log('💳 Processing Google Pay for order:', orderId);

    const paymentDto: CreatePaymentDto = {
      orderId: orderId,
      method: 'googlePay',
      amount: this.total,
      googlePayToken: this.googlePayToken,
    };

    console.log('📤 Sending payment:', paymentDto);

    const result = await this.paymentService.processPayment(paymentDto).toPromise();

    console.log('✅ Payment result:', result);

    if (result?.payment) {
      this.completeOrder(result.payment, orderId);
    } else {
      throw new Error('Payment processing failed');
    }
  }

// أضف هذه الدالة في الكلاس
private convertCountryNameToCode(countryName: string): string {
  const countryMap: { [key: string]: string } = {
    'egypt': 'EG',
    'united states': 'US',
    'usa': 'US',
    'united kingdom': 'GB',
    'uk': 'GB',
    'saudi arabia': 'SA',
    'uae': 'AE',
    'united arab emirates': 'AE'
  };
  
  return countryMap[countryName.toLowerCase()] || countryName;
}

// ثم عدل دالة processStripePayment
// ✅ FIXED: Stripe Payment with Proper Error Handling
private async processStripePayment(orderId: number): Promise<void> {
  if (!this.stripe || !this.cardElement) {
    throw new Error('Stripe not initialized');
  }

  try {
    console.log('💳 Creating Stripe Payment Intent...');
    
    // ✅ Step 1: Create Payment Intent
    const intentResponse = await this.paymentService
      .createStripeIntent(this.total, 'usd')
      .toPromise();

    if (!intentResponse?.data?.clientSecret) {
      throw new Error('Failed to create payment intent');
    }

    console.log('✅ Payment Intent created:', intentResponse.data.paymentIntentId);

    // ✅ Step 2: Validate Country Code
    const countryCode = this.billingAddress.country.toUpperCase();
    
    if (countryCode.length !== 2) {
      throw new Error('Invalid country code. Please select a valid country.');
    }

    console.log('📍 Country code:', countryCode);

    // ✅ Step 3: Confirm Card Payment
    const { error, paymentIntent } = await this.stripe.confirmCardPayment(
      intentResponse.data.clientSecret,
      {
        payment_method: {
          card: this.cardElement,
          billing_details: {
            name: this.paymentInfo.cardName || `${this.billingAddress.firstName} ${this.billingAddress.lastName}`,
            email: this.billingAddress.email,
            phone: this.billingAddress.phoneNumber,
            address: {
              line1: this.billingAddress.streetAddress,
              line2: this.billingAddress.apartment || undefined,
              city: this.billingAddress.city,
              country: countryCode, // ✅ Already 2-letter code from select
              postal_code: this.billingAddress.zipCode,
            }
          },
        }
      }
    );

    // ✅ Step 4: Handle Stripe Errors
    if (error) {
      console.error('❌ Stripe error:', error);
      
      // ✅ User-friendly error messages
      let errorMessage = 'Payment failed. ';
      
      switch (error.type) {
        case 'card_error':
          errorMessage += error.message || 'Your card was declined.';
          break;
        case 'validation_error':
          errorMessage += 'Please check your card details.';
          break;
        case 'invalid_request_error':
          errorMessage += 'Invalid payment request. Please try again.';
          break;
        default:
          errorMessage += 'Please try again or use a different payment method.';
      }
      
      throw new Error(errorMessage);
    }

    // ✅ Step 5: Verify Payment Success
    if (!paymentIntent || paymentIntent.status !== 'succeeded') {
      throw new Error('Payment was not completed successfully');
    }

    console.log('✅ Payment succeeded:', paymentIntent.id);

    // ✅ Step 6: Save Payment to Backend
    const paymentDto: CreatePaymentDto = {
      orderId: orderId,
      method: this.paymentInfo.paymentMethod,
      amount: this.total,
      cardToken: paymentIntent.id,
    };

    console.log('📤 Saving payment to backend...');

    const result = await this.paymentService.processPayment(paymentDto).toPromise();

    if (!result?.payment) {
      throw new Error('Failed to save payment information');
    }

    console.log('✅ Payment saved successfully');

    // ✅ Step 7: Complete Order
    this.completeOrder(result.payment, orderId);

  } catch (error: any) {
    console.error('❌ Stripe payment error:', error);
    
    // ✅ Show user-friendly error
    this.paymentError = error.message || 'Payment processing failed. Please try again.';
    this.isProcessingPayment = false;
    
    throw error;
  }
}

  // ✅ VODAFONE CASH
  private async processVodafoneCashPayment(orderId: number): Promise<void> {
    if (!this.showVodafoneOTP) {
      const vodafoneDto: VodafoneCashRequestDto = {
        phoneNumber: this.paymentInfo.vodafoneNumber,
        amount: this.total,
        orderId: orderId,
      };

      const result = await this.paymentService.initiateVodafoneCash(vodafoneDto).toPromise();

      if (result?.paymentId) {
        this.showVodafoneOTP = true;
        this.vodafonePaymentId = result.paymentId;
        this.isProcessingPayment = false;
      }
    } else {
      const verifyDto: VodafoneCashVerifyDto = {
        phoneNumber: this.paymentInfo.vodafoneNumber,
        otp: this.paymentInfo.vodafoneOTP,
        paymentId: this.vodafonePaymentId,
      };

      const result = await this.paymentService.verifyVodafoneCash(verifyDto).toPromise();

      if (result) {
        this.completeOrder(
          {
            id: this.vodafonePaymentId,
            orderId: orderId,
            transactionId: `VFC_${this.vodafonePaymentId}`,
            amount: this.total,
          },
          orderId
        );
      }
    }
  }

  private completeOrder(paymentInfo: any, orderId: number): void {
    console.log('🎉 Order completed!', { paymentInfo, orderId });

    alert(
      `🎉 Order placed successfully!\n\nOrder #: ${orderId}\nPayment ID: ${paymentInfo.transactionId || paymentInfo.id}\nAmount: $${paymentInfo.amount.toFixed(2)}`
    );

    this.router.navigate(['/Order']).then(() => {
      this.cartService.getCart().subscribe();
    });
  }

  // ==================== ADDRESS ====================
  loadUserAddresses(): void {
    this.addressService.getUserAddresses().subscribe({
      next: (response) => {
        this.userAddresses = response.addresses;
        const defaultAddress = this.userAddresses.find((addr) => addr.isDefault);
        if (defaultAddress) {
          setTimeout(() => {
            this.fillAddressData(defaultAddress);
            this.selectedAddressId = defaultAddress.id;
            this.cdr.detectChanges();
          }, 0);
        }
      },
    });
  }

  fillAddressData(address: Address): void {
    this.billingAddress = {
      firstName: address.firstName,
      lastName: address.lastName,
      email: address.email,
      phoneNumber: address.phoneNumber,
      streetAddress: address.streetAddress,
      apartment: address.apartment || '',
      city: address.city,
      country: address.country,
      zipCode: address.zipCode,
    };
  }

  onAddressSelect(addressId: number): void {
    this.selectedAddressId = addressId;
    const selected = this.userAddresses.find((addr) => addr.id === addressId);
    if (selected) {
      this.fillAddressData(selected);
      this.showAddressForm = false;
    }
  }

  onAddNewAddress(): void {
    this.showAddressForm = true;
    this.selectedAddressId = null;
  }

  // ==================== HELPERS ====================
  private isFormValid(): boolean {
    const fields = [
      this.billingAddress.firstName,
      this.billingAddress.lastName,
      this.billingAddress.email,
      this.billingAddress.phoneNumber,
      this.billingAddress.streetAddress,
      this.billingAddress.city,
      this.billingAddress.country,
    ];

    if (fields.some((f) => !f || f.trim() === '')) return false;
    if (!this.paymentInfo.paymentMethod) return false;

    return true;
  }

  async applyPromoCode(code: string): Promise<void> {
    if (!code.trim()) {
      this.showPromoMessage('Enter promo code', 'error');
      return;
    }

    this.isApplyingPromo = true;

    try {
      const dto: ValidateCouponDto = {
        code: code.trim(),
        orderAmount: this.subtotal,
        productIds: this.cartItems.map((i) => i.productId),
      };

      const result = await this.couponService.validateCoupon(dto).toPromise();

      if (result?.result.isValid) {
        this.promoCode = code;
        this.promoDiscount = (result.result.discountAmount / this.subtotal) * 100;
        this.calculateTotalWithDiscount();
        this.showPromoMessage('Promo applied!', 'success');
      } else {
        this.showPromoMessage('Invalid promo code', 'error');
      }
    } catch (error) {
      this.showPromoMessage('Error applying promo', 'error');
    } finally {
      this.isApplyingPromo = false;
    }
  }

  private calculateTotalWithDiscount(): void {
    setTimeout(() => {
      if (this.promoDiscount > 0) {
        const discountAmount = (this.subtotal * this.promoDiscount) / 100;
        this.total = this.subtotal - discountAmount + this.shippingCost;
      } else {
        this.total = this.subtotal + this.shippingCost;
      }
      this.cdr.markForCheck();
    }, 0);
  }

  private showPromoMessage(message: string, type: 'success' | 'error'): void {
    this.promoMessage = message;
    this.promoMessageType = type;
    setTimeout(() => {
      this.promoMessage = '';
      this.promoMessageType = '';
    }, 5000);
  }

  getTotalQuantity(): number {
    return this.cartItems.reduce((total, item) => total + item.quantity, 0);
  }

  goBackToCart(): void {
    this.router.navigate(['/cart']);
  }
}