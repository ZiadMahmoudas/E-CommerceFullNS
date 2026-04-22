// API/Services/Implementation/PaymentService.cs - ✅ FINAL FIX
using API.Entities.paymentMethod;
using API.enums;
using API.Repo.interfaceRepo;
using API.services.interfaceService;
using Stripe;
using Microsoft.Extensions.Caching.Memory;

namespace API.Services.Implementation
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepo _paymentRepo;
        private readonly IOrderRepo _orderRepo;
        private readonly ILogger<PaymentService> _logger;
        private readonly IMemoryCache _cache;
        private readonly IServiceScopeFactory _scopeFactory; // ✅ NEW

        public PaymentService(
            IPaymentRepo paymentRepo,
            IOrderRepo orderRepo,
            ILogger<PaymentService> logger,
            IMemoryCache cache,
            IServiceScopeFactory scopeFactory) // ✅ Added
        {
            _paymentRepo = paymentRepo;
            _orderRepo = orderRepo;
            _logger = logger;
            _cache = cache;
            _scopeFactory = scopeFactory; // ✅ Initialize
        }

        public async Task<(bool success, string message, PaymentIntentDto? data)> CreatePaymentIntentAsync(
            string userId, decimal amount)
        {
            try
            {
                _logger.LogInformation($"💳 Creating payment intent for User: {userId}, Amount: ${amount}");

                var options = new PaymentIntentCreateOptions
                {
                    Amount = (long)(amount * 100),
                    Currency = "usd",
                    AutomaticPaymentMethods = new PaymentIntentAutomaticPaymentMethodsOptions
                    {
                        Enabled = true,
                    },
                };

                var service = new PaymentIntentService();
                var intent = await service.CreateAsync(options);

                var result = new PaymentIntentDto
                {
                    ClientSecret = intent.ClientSecret,
                    PaymentIntentId = intent.Id,
                    Amount = amount,
                    Currency = "USD"
                };

                _logger.LogInformation($"✅ Payment intent created: {intent.Id}");
                return (true, "Payment intent created", result);
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error creating payment intent: {ex.Message}\n{ex.StackTrace}");
                return (false, "Failed to create payment intent", null);
            }
        }

        public async Task<(bool success, string message, PaymentDto? data)> ProcessPaymentAsync(
            string userId, CreatePaymentDto dto)
        {
            try
            {
                _logger.LogInformation($"💳 Processing {dto.Method} payment - User: {userId}, Order: #{dto.OrderId}, Amount: ${dto.Amount}");

                var order = await _orderRepo.GetOrderByIdAsync(dto.OrderId);
                if (order == null)
                {
                    _logger.LogWarning($"⚠️ Order #{dto.OrderId} not found");
                    return (false, "Order not found", null);
                }

                if (order.UserId != userId)
                {
                    _logger.LogWarning($"⚠️ Unauthorized access");
                    return (false, "Unauthorized", null);
                }

                var paymentMethodName = dto.Method.ToLower() switch
                {
                    "creditcard" => "CreditCard",
                    "debitcard" => "DebitCard",
                    "paypal" => "PayPal",
                    "vodafonecash" => "VodafoneCash",
                    "googlepay" => "GooglePay",
                    _ => dto.Method
                };

                _logger.LogInformation($"📝 Creating payment record - Method: {paymentMethodName}");

                var payment = new Payment
                {
                    UserId = userId,
                    OrderId = dto.OrderId,
                    Method = (PaymentMethods)Enum.Parse(typeof(PaymentMethods), paymentMethodName),
                    Amount = dto.Amount,
                    Currency = "USD",
                    Status = PaymentStatus.Pending,
                    CreatedAt = DateTime.UtcNow
                };

                switch (paymentMethodName.ToLower())
                {
                    case "creditcard":
                    case "debitcard":
                        if (string.IsNullOrEmpty(dto.CardToken))
                            return (false, "Card payment token is required", null);

                        payment.TransactionId = dto.CardToken;
                        payment.Status = PaymentStatus.Completed;
                        payment.CompletedAt = DateTime.UtcNow;
                        break;

                    case "googlepay":
                        if (string.IsNullOrEmpty(dto.GooglePayToken))
                            return (false, "Google Pay token is required", null);

                        payment.TransactionId = dto.GooglePayToken;
                        payment.Status = PaymentStatus.Completed;
                        payment.CompletedAt = DateTime.UtcNow;
                        break;

                    case "paypal":
                        if (string.IsNullOrEmpty(dto.PayPalOrderId))
                            return (false, "PayPal order ID is required", null);

                        payment.TransactionId = dto.PayPalOrderId;
                        payment.Status = PaymentStatus.Completed;
                        payment.CompletedAt = DateTime.UtcNow;
                        break;

                    case "vodafonecash":
                        if (string.IsNullOrEmpty(dto.PhoneNumber))
                            return (false, "Phone number is required for Vodafone Cash", null);

                        payment.PhoneNumber = dto.PhoneNumber;
                        payment.Status = PaymentStatus.Pending;
                        break;

                    default:
                        return (false, "Unsupported payment method", null);
                }

                _logger.LogInformation($"💾 Saving payment to database...");
                var createdPayment = await _paymentRepo.CreatePaymentAsync(payment);
                _logger.LogInformation($"✅ Payment saved - ID: {createdPayment.Id}");

                if (payment.Status == PaymentStatus.Completed)
                {
                    order.PaymentStatus = PaymentStatus.Completed;
                    order.Status = OrderStatus.Processing;
                    await _orderRepo.UpdateOrderAsync(order);
                    _logger.LogInformation($"✅ Order #{order.Id} updated to Processing");

                    // ✅ Send WhatsApp using new scope
                    var orderId = order.Id;
                    var orderPhone = order.PhoneNumber;
                    var paymentAmount = payment.Amount;

                    _ = Task.Run(async () =>
                    {
                        try
                        {
                            // ✅ Create new scope for background task
                            using var scope = _scopeFactory.CreateScope();
                            var whatsAppService = scope.ServiceProvider.GetRequiredService<WhatsAppService>();
                            
                            var phone = orderPhone.Replace("+", "").Replace(" ", "").Replace("-", "");
                            
                            if (!phone.StartsWith("20") && phone.Length == 11)
                            {
                                phone = "20" + phone;
                            }

                            _logger.LogInformation($"📱 Sending WhatsApp to: {phone}");

                            var message = 
                                $"🎉 *تم تأكيد طلبك بنجاح!*\n\n" +
                                $"📦 رقم الطلب: #{orderId}\n" +
                                $"💰 المبلغ: ${paymentAmount:F2}\n" +
                                $"📅 {DateTime.UtcNow:dd/MM/yyyy HH:mm}\n\n" +
                                $"✅ سيتم الشحن خلال 24-48 ساعة\n" +
                                $"📍 يمكنك تتبع الطلب من حسابك";

                            var sent = await whatsAppService.SendTextMessageAsync(phone, message);
                            
                            if (sent)
                            {
                                _logger.LogInformation($"✅ WhatsApp sent successfully to {phone}");
                                
                                await Task.Delay(3000);

                                var buttons = new List<WhatsAppButton>
                                {
                                    new WhatsAppButton { Id = "track_order", Title = "📦 تتبع الطلب" },
                                    new WhatsAppButton { Id = "view_products", Title = "🛍️ تسوق المزيد" },
                                    new WhatsAppButton { Id = "contact_support", Title = "💬 الدعم" }
                                };

                                await whatsAppService.SendButtonsMessageAsync(
                                    phone, "ماذا تريد بعد؟", "اختر من القائمة", buttons);

                                _logger.LogInformation($"✅ Buttons sent to {phone}");
                            }
                            else
                            {
                                _logger.LogWarning($"⚠️ Failed to send WhatsApp to {phone}");
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError($"❌ WhatsApp notification error: {ex.Message}\n{ex.StackTrace}");
                        }
                    });
                }

                return (true, "Payment processed successfully", MapToPaymentDto(createdPayment));
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ CRITICAL ERROR: {ex.Message}\n{ex.StackTrace}");
                return (false, $"Payment failed: {ex.Message}", null);
            }
        }

        public async Task<(bool success, string message, int paymentId)> RequestVodafoneCashPaymentAsync(
            string userId, VodafoneCashRequestDto dto)
        {
            try
            {
                var order = await _orderRepo.GetOrderByIdAsync(dto.OrderId);
                if (order == null)
                    return (false, "Order not found", 0);

                var payment = new Payment
                {
                    UserId = userId,
                    OrderId = dto.OrderId,
                    Method = PaymentMethods.VodafoneCash,
                    Amount = dto.Amount,
                    PhoneNumber = dto.PhoneNumber,
                    Status = PaymentStatus.Pending,
                    CreatedAt = DateTime.UtcNow
                };

                var createdPayment = await _paymentRepo.CreatePaymentAsync(payment);

                var otp = new Random().Next(100000, 999999).ToString();
                var cacheKey = $"VFC_OTP_{dto.PhoneNumber}_{createdPayment.Id}";
                _cache.Set(cacheKey, otp, TimeSpan.FromMinutes(5));

                _logger.LogWarning($"📲 OTP: {otp}");
                return (true, $"OTP sent to {dto.PhoneNumber}", createdPayment.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error: {ex.Message}");
                return (false, "Failed to request payment", 0);
            }
        }

        public async Task<(bool success, string message)> VerifyVodafoneCashOTPAsync(VodafoneCashVerifyDto dto)
        {
            try
            {
                var payment = await _paymentRepo.GetPaymentByIdAsync(dto.PaymentId);
                if (payment == null)
                    return (false, "Payment not found");

                var cacheKey = $"VFC_OTP_{dto.PhoneNumber}_{dto.PaymentId}";

                if (_cache.TryGetValue<string>(cacheKey, out var cachedOTP))
                {
                    if (cachedOTP == dto.OTP)
                    {
                        payment.Status = PaymentStatus.Completed;
                        payment.CompletedAt = DateTime.UtcNow;
                        payment.TransactionId = $"VFC-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";

                        await _paymentRepo.UpdatePaymentAsync(payment);

                        var order = await _orderRepo.GetOrderByIdAsync(payment.OrderId);
                        if (order != null)
                        {
                            order.PaymentStatus = PaymentStatus.Completed;
                            order.Status = OrderStatus.Processing;
                            await _orderRepo.UpdateOrderAsync(order);

                            // ✅ Send WhatsApp with new scope
                            var orderPhone = order.PhoneNumber;
                            var orderId = order.Id;
                            var paymentAmount = payment.Amount;

                            _ = Task.Run(async () =>
                            {
                                try
                                {
                                    using var scope = _scopeFactory.CreateScope();
                                    var whatsAppService = scope.ServiceProvider.GetRequiredService<WhatsAppService>();

                                    var phone = orderPhone.Replace("+", "").Replace(" ", "").Replace("-", "");
                                    if (!phone.StartsWith("20") && phone.Length == 11)
                                        phone = "20" + phone;

                                    await whatsAppService.SendTextMessageAsync(phone,
                                        $"🎉 *تم تأكيد طلبك بنجاح!*\n\n" +
                                        $"📦 #{orderId}\n💰 ${paymentAmount:F2}\n" +
                                        $"✅ سيتم الشحن خلال 24-48 ساعة");
                                }
                                catch (Exception ex)
                                {
                                    _logger.LogError($"❌ WhatsApp error: {ex.Message}");
                                }
                            });
                        }

                        _cache.Remove(cacheKey);
                        return (true, "Payment completed successfully");
                    }
                    return (false, "Invalid OTP");
                }
                return (false, "OTP expired");
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error: {ex.Message}");
                return (false, "Failed to verify OTP");
            }
        }

        public async Task<(bool success, string message, List<API.Entities.paymentMethod.PaymentMethod> data)> GetActivePaymentMethodsAsync()
        {
            try
            {
                var methods = await _paymentRepo.GetActivePaymentMethodsAsync();
                return (true, "Payment methods retrieved", methods);
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error: {ex.Message}");
                return (false, "Failed to get payment methods", new List<API.Entities.paymentMethod.PaymentMethod>());
            }
        }

        public async Task<(bool success, string message, List<UserPaymentMethod> data)> GetUserPaymentMethodsAsync(string userId)
        {
            try
            {
                var methods = await _paymentRepo.GetUserPaymentMethodsAsync(userId);
                return (true, "User payment methods retrieved", methods);
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error: {ex.Message}");
                return (false, "Failed to get payment methods", new List<UserPaymentMethod>());
            }
        }

        public async Task<(bool success, string message, List<PaymentDto> data)> GetUserPaymentHistoryAsync(string userId)
        {
            try
            {
                var payments = await _paymentRepo.GetUserPaymentsAsync(userId);
                var paymentDtos = payments.Select(MapToPaymentDto).ToList();
                return (true, "Payment history retrieved", paymentDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error: {ex.Message}");
                return (false, "Failed to get payment history", new List<PaymentDto>());
            }
        }

        public async Task<(bool success, string message)> ConfirmPaymentAsync(int paymentId, string paymentIntentId)
        {
            try
            {
                var payment = await _paymentRepo.GetPaymentByIdAsync(paymentId);
                if (payment == null)
                    return (false, "Payment not found");

                payment.TransactionId = paymentIntentId;
                payment.Status = PaymentStatus.Completed;
                payment.CompletedAt = DateTime.UtcNow;

                await _paymentRepo.UpdatePaymentAsync(payment);
                return (true, "Payment confirmed");
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error: {ex.Message}");
                return (false, "Failed to confirm payment");
            }
        }

        public async Task<(bool success, string message)> AddUserPaymentMethodAsync(string userId, UserPaymentMethod method)
        {
            try
            {
                method.UserId = userId;
                await _paymentRepo.AddUserPaymentMethodAsync(method);
                return (true, "Payment method added");
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error: {ex.Message}");
                return (false, "Failed to add payment method");
            }
        }

        public async Task<(bool success, string message)> DeleteUserPaymentMethodAsync(string userId, int methodId)
        {
            try
            {
                var method = await _paymentRepo.GetUserPaymentMethodByIdAsync(methodId);
                if (method == null || method.UserId != userId)
                    return (false, "Payment method not found");

                await _paymentRepo.DeleteUserPaymentMethodAsync(methodId);
                return (true, "Payment method deleted");
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error: {ex.Message}");
                return (false, "Failed to delete payment method");
            }
        }

        private PaymentDto MapToPaymentDto(Payment payment)
        {
            return new PaymentDto
            {
                Id = payment.Id,
                OrderId = payment.OrderId,
                Method = payment.Method.ToString(),
                Status = payment.Status.ToString(),
                Amount = payment.Amount,
                Currency = payment.Currency,
                TransactionId = payment.TransactionId,
                CardLast4 = payment.CardLast4,
                CardBrand = payment.CardBrand,
                CreatedAt = payment.CreatedAt,
                CompletedAt = payment.CompletedAt
            };
        }
    }
}