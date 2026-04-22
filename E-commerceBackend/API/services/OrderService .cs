// API/services/OrderService.cs - FIXED VERSION
using API.DTOS.Order;
using API.Entities.order;
using API.enums;
using API.Repo.interfaceRepo;
using API.services.interfaceService;

namespace API.services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepo _orderRepo;
        private readonly ICartRepo _cartRepo;
        private readonly ICouponRepo _couponRepo;
        private readonly ILogger<OrderService> _logger;

        public OrderService(
            IOrderRepo orderRepo,
            ICartRepo cartRepo,
            ICouponRepo couponRepo,
            ILogger<OrderService> logger)
        {
            _orderRepo = orderRepo;
            _cartRepo = cartRepo;
            _couponRepo = couponRepo;
            _logger = logger;
        }

        public async Task<(bool success, string message, OrderDto? data)> CreateOrderAsync(string userId, CreateOrderDto dto)
        {
            try
            {
                _logger.LogInformation($"🛒 Creating order for user: {userId}");

                // Get cart items
                var cartItems = await _cartRepo.GetUserCartAsync(userId);

                if (!cartItems.Any())
                {
                    return (false, "Cart is empty", null);
                }

                // Calculate amounts
                decimal subtotal = cartItems.Sum(item => item.PriceAtAdd * item.Quantity);
                decimal shippingCost = 30; // Fixed shipping cost
                decimal discountAmount = 0;

                // Apply coupon if provided
                if (!string.IsNullOrEmpty(dto.PromoCode))
                {
                    // var coupon = await _couponRepo.GetCouponByCodeAsync(dto.PromoCode);
                    // if (coupon != null)
                    // {
                    //     switch (coupon.DiscountType)
                    //     {
                    //         case DiscountType.Percentage:
                    //             discountAmount = subtotal * (coupon.DiscountValue / 100);
                    //             if (coupon.MaxDiscountAmount.HasValue && discountAmount > coupon.MaxDiscountAmount.Value)
                    //                 discountAmount = coupon.MaxDiscountAmount.Value;
                    //             break;
                    //         case DiscountType.FixedAmount:
                    //             discountAmount = coupon.DiscountValue;
                    //             break;
                    //         case DiscountType.FreeShipping:
                    //             shippingCost = 0;
                    //             break;
                    //     }
                    // }
                }

                decimal totalAmount = subtotal - discountAmount + shippingCost;

                // Generate order number
                var orderNumber = await _orderRepo.GenerateOrderNumberAsync();

                // ✅ FIXED: Parse PaymentMethod safely
                PaymentMethods paymentMethodEnum = PaymentMethods.CreditCard; // Default
                if (!string.IsNullOrEmpty(dto.PaymentMethod))
                {
                    if (Enum.TryParse<PaymentMethods>(dto.PaymentMethod, true, out var parsedMethod))
                    {
                        paymentMethodEnum = parsedMethod;
                    }
                }

                // Create order
                var order = new Order
                {
                    UserId = userId,
                    OrderNumber = orderNumber,
                    FirstName = dto.FirstName,
                    LastName = dto.LastName,
                    Email = dto.Email,
                    PhoneNumber = dto.PhoneNumber,
                    StreetAddress = dto.StreetAddress,
                    Apartment = dto.Apartment,
                    City = dto.City,
                    State = dto.State,
                    ZipCode = dto.ZipCode,
                    Country = dto.Country,
                    Subtotal = subtotal,
                    ShippingCost = shippingCost,
                    DiscountAmount = discountAmount,
                    TotalAmount = totalAmount,
                    PaymentMethod = paymentMethodEnum,
                    CardLastFourDigits = dto.CardLastFourDigits,
                    VodafoneNumber = dto.VodafoneNumber,
                    PromoCode = dto.PromoCode,
                    Notes = dto.Notes,
                    Status = OrderStatus.Pending,
                    PaymentStatus = PaymentStatus.Pending,
                    PayPalTransactionId = dto.PaymentMethod // ✅ Link to payment
                };

                // Add order items
                foreach (var cartItem in cartItems)
                {
                    order.OrderItems.Add(new OrderItem
                    {
                        ProductId = cartItem.ProductId,
                        ProductName = cartItem.Product.Name,
                        Price = cartItem.PriceAtAdd,
                        Quantity = cartItem.Quantity,
                        Subtotal = cartItem.PriceAtAdd * cartItem.Quantity
                    });
                }

                var createdOrder = await _orderRepo.CreateOrderAsync(order);
                await _cartRepo.ClearUserCartAsync(userId);
                if (!string.IsNullOrEmpty(dto.PromoCode))
                {
                    // var coupon = await _couponRepo.GetCouponByCodeAsync(dto.PromoCode);
                    // if (coupon != null)
                    // {
                    //     coupon.TimesUsed++;
                    //     await _couponRepo.UpdateCouponAsync(coupon);

                    //     await _couponRepo.AddCouponUsageAsync(new Entities.Coupons.CouponUsage
                    //     {
                    //         CouponId = coupon.Id,
                    //         UserId = userId,
                    //         OrderAmount = subtotal,
                    //         DiscountAmount = discountAmount,
                    //         UsedAt = DateTime.UtcNow
                    //     });
                    // }
                }

                _logger.LogInformation($"✅ Order created: {orderNumber} (ID: {createdOrder.Id})");

                return (true, "Order created successfully", MapToOrderDto(createdOrder));
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error creating order: {ex.Message}\n{ex.StackTrace}");
                return (false, $"An error occurred: {ex.Message}", null);
            }
        }

        public async Task<(bool success, string message, OrderDto? data)> GetOrderByIdAsync(int id, string userId)
        {
            try
            {
                var order = await _orderRepo.GetOrderByIdAsync(id);

                if (order == null)
                    return (false, "Order not found", null);

                if (order.UserId != userId)
                    return (false, "Unauthorized", null);

                return (true, "Order retrieved successfully", MapToOrderDto(order));
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error getting order: {ex.Message}");
                return (false, "An error occurred", null);
            }
        }

        public async Task<(bool success, string message, List<OrderDto> data)> GetUserOrdersAsync(string userId)
        {
            try
            {
                var orders = await _orderRepo.GetUserOrdersAsync(userId);
                var orderDtos = orders.Select(MapToOrderDto).ToList();

                return (true, "Orders retrieved successfully", orderDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error getting user orders: {ex.Message}");
                return (false, "An error occurred", new List<OrderDto>());
            }
        }

        public async Task<(bool success, string message, List<OrderDto> data)> GetAllOrdersAsync()
        {
            try
            {
                var orders = await _orderRepo.GetAllOrdersAsync();
                var orderDtos = orders.Select(MapToOrderDto).ToList();

                return (true, "Orders retrieved successfully", orderDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error getting all orders: {ex.Message}");
                return (false, "An error occurred", new List<OrderDto>());
            }
        }

        public async Task<(bool success, string message)> UpdateOrderStatusAsync(int id, UpdateOrderStatusDto dto)
        {
            try
            {
                var order = await _orderRepo.GetOrderByIdAsync(id);

                if (order == null)
                    return (false, "Order not found");

                order.Status = dto.Status;
                order.TrackingNumber = dto.TrackingNumber;
                order.Notes = dto.Notes;

                if (dto.Status == OrderStatus.Shipped && !order.ShippedDate.HasValue)
                    order.ShippedDate = DateTime.UtcNow;

                if (dto.Status == OrderStatus.Delivered && !order.DeliveredDate.HasValue)
                    order.DeliveredDate = DateTime.UtcNow;

                await _orderRepo.UpdateOrderAsync(order);

                return (true, "Order status updated successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error updating order status: {ex.Message}");
                return (false, "An error occurred");
            }
        }

        public async Task<(bool success, string message)> CancelOrderAsync(int id, string userId)
        {
            try
            {
                var order = await _orderRepo.GetOrderByIdAsync(id);

                if (order == null)
                    return (false, "Order not found");

                if (order.UserId != userId)
                    return (false, "Unauthorized");

                if (order.Status != OrderStatus.Pending && order.Status != OrderStatus.Processing)
                    return (false, "Order cannot be cancelled");

                order.Status = OrderStatus.Cancelled;
                await _orderRepo.UpdateOrderAsync(order);

                return (true, "Order cancelled successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error cancelling order: {ex.Message}");
                return (false, "An error occurred");
            }
        }

        private OrderDto MapToOrderDto(Order order)
        {
            return new OrderDto
            {
                Id = order.Id,
                OrderNumber = order.OrderNumber,
                FirstName = order.FirstName,
                LastName = order.LastName,
                Email = order.Email,
                PhoneNumber = order.PhoneNumber,
                StreetAddress = order.StreetAddress,
                Apartment = order.Apartment,
                City = order.City,
                Country = order.Country,
                Subtotal = order.Subtotal,
                ShippingCost = order.ShippingCost,
                DiscountAmount = order.DiscountAmount,
                TotalAmount = order.TotalAmount,
                PaymentMethod = order.PaymentMethod.ToString(),
                PaymentStatus = order.PaymentStatus.ToString(),
                Status = order.Status.ToString(),
                OrderDate = order.OrderDate,
                TrackingNumber = order.TrackingNumber,
                Items = order.OrderItems.Select(oi => new OrderItemDto
                {
                    Id = oi.Id,
                    ProductId = oi.ProductId,
                    ProductName = oi.ProductName,
                    Price = oi.Price,
                    Quantity = oi.Quantity,
                    Subtotal = oi.Subtotal,
                    ImageUrl = oi.Product?.ImageUrl ?? string.Empty  // ✅ Safe navigation
                }).ToList()
            };
        }
    }
}