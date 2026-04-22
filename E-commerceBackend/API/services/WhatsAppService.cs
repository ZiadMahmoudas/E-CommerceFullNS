// API/Services/WhatsAppService.cs - ✅ FIXED HttpClient Disposal Issue
using System.Text;
using Newtonsoft.Json;

namespace API.Services
{
    public class WhatsAppService
    {
        private readonly ILogger<WhatsAppService> _logger;
        private readonly IConfiguration _configuration;
        private readonly string _phoneNumberId;
        private readonly string _accessToken;
        private readonly string _supportNumber;
        private readonly IHttpClientFactory _httpClientFactory; // ✅ Changed to Factory
        private readonly GeminiService _openAIService;

        public WhatsAppService(
            ILogger<WhatsAppService> logger,
            IConfiguration configuration,
            IHttpClientFactory httpClientFactory, // ✅ Changed parameter
            GeminiService openAIService)
        {
            _logger = logger;
            _configuration = configuration;
            _phoneNumberId = configuration["WhatsApp:PhoneNumberId"]!;
            _accessToken = configuration["WhatsApp:AccessToken"]!;
            _supportNumber = configuration["WhatsApp:SupportNumber"] ?? "+201234567890";
            _httpClientFactory = httpClientFactory; // ✅ Store factory
            _openAIService = openAIService;
        }

        // ✅ Send Simple Text Message
        public async Task<bool> SendTextMessageAsync(string toPhoneNumber, string message)
        {
            try
            {
                _logger.LogInformation($"📤 Preparing to send WhatsApp to: {toPhoneNumber}");
                
                var url = $"https://graph.facebook.com/v21.0/{_phoneNumberId}/messages";

                var payload = new
                {
                    messaging_product = "whatsapp",
                    to = toPhoneNumber,
                    type = "text",
                    text = new { body = message }
                };

                var json = JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                // ✅ Create new HttpClient for each request
                using var httpClient = _httpClientFactory.CreateClient();
                httpClient.DefaultRequestHeaders.Clear();
                httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_accessToken}");

                _logger.LogInformation($"🚀 Sending request to WhatsApp API...");
                var response = await httpClient.PostAsync(url, content);
                var result = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation($"✅ WhatsApp sent successfully to {toPhoneNumber}");
                    _logger.LogInformation($"📋 Response: {result}");
                    return true;
                }
                else
                {
                    _logger.LogError($"❌ WhatsApp API Error: {result}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ SendTextMessage Exception: {ex.Message}\n{ex.StackTrace}");
                return false;
            }
        }

        // ✅ Send Interactive Buttons
        public async Task<bool> SendButtonsMessageAsync(
            string toPhoneNumber,
            string headerText,
            string bodyText,
            List<WhatsAppButton> buttons)
        {
            try
            {
                var url = $"https://graph.facebook.com/v21.0/{_phoneNumberId}/messages";

                var payload = new
                {
                    messaging_product = "whatsapp",
                    to = toPhoneNumber,
                    type = "interactive",
                    interactive = new
                    {
                        type = "button",
                        header = new { type = "text", text = headerText },
                        body = new { text = bodyText },
                        action = new
                        {
                            buttons = buttons.Select(b => new
                            {
                                type = "reply",
                                reply = new
                                {
                                    id = b.Id,
                                    title = b.Title.Substring(0, Math.Min(b.Title.Length, 20))
                                }
                            }).Take(3).ToArray()
                        }
                    }
                };

                var json = JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                // ✅ Create new HttpClient for each request
                using var httpClient = _httpClientFactory.CreateClient();
                httpClient.DefaultRequestHeaders.Clear();
                httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_accessToken}");

                var response = await httpClient.PostAsync(url, content);

                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation($"✅ Buttons sent to {toPhoneNumber}");
                    return true;
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    _logger.LogError($"❌ Buttons Error: {error}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ SendButtons Exception: {ex.Message}");
                return false;
            }
        }

        // ✅ Handle Incoming Messages (WITH OpenAI)
        public async Task HandleIncomingMessageAsync(string fromPhone, string messageText)
        {
            try
            {
                _logger.LogInformation($"📨 Processing: {fromPhone} → {messageText}");

                var lowerText = messageText.ToLower().Trim();

                // ✅ Intent Detection
                if (lowerText.Contains("منتج") || lowerText.Contains("product") || 
                    lowerText.Contains("اشتري") || lowerText.Contains("buy") ||
                    lowerText.Contains("شراء") || lowerText.Contains("shop"))
                {
                    var recommendation = await _openAIService.GetProductRecommendationAsync(messageText);
                    await SendTextMessageAsync(fromPhone, recommendation);

                    await Task.Delay(2000);

                    var buttons = new List<WhatsAppButton>
                    {
                        new WhatsAppButton { Id = "view_products", Title = "🛍️ عرض المنتجات" },
                        new WhatsAppButton { Id = "track_order", Title = "📦 تتبع طلب" },
                        new WhatsAppButton { Id = "contact_support", Title = "💬 الدعم" }
                    };
                    await SendButtonsMessageAsync(fromPhone, "خدماتنا", "كيف يمكنني مساعدتك؟", buttons);
                }
                else if (lowerText.Contains("طلب") || lowerText.Contains("order") || lowerText.Contains("track"))
                {
                    await SendTextMessageAsync(fromPhone, 
                        "📦 *تتبع طلبك*\n\n" +
                        "أرسل رقم الطلب (مثال: #12345)\n" +
                        "أو اضغط الزر أدناه للدخول للموقع");

                    await Task.Delay(2000);
                    
                    var buttons = new List<WhatsAppButton>
                    {
                        new WhatsAppButton { Id = "goto_website", Title = "🌐 زيارة الموقع" },
                        new WhatsAppButton { Id = "contact_support", Title = "💬 تواصل معنا" }
                    };
                    await SendButtonsMessageAsync(fromPhone, "تتبع الطلب", "اختر الخيار المناسب", buttons);
                }
                else if (lowerText.Contains("دعم") || lowerText.Contains("support") || 
                         lowerText.Contains("مساعدة") || lowerText.Contains("help"))
                {
                    await SendTextMessageAsync(fromPhone,
                        $"💬 *الدعم الفني*\n\n" +
                        $"📞 للتواصل المباشر:\n" +
                        $"{_supportNumber}\n\n" +
                        $"⏰ متاح 24/7\n" +
                        $"✅ أو اكتب سؤالك وسأساعدك فوراً!");
                }
                else
                {
                    var aiResponse = await _openAIService.GetChatResponseAsync(messageText);
                    await SendTextMessageAsync(fromPhone, aiResponse);

                    await Task.Delay(2000);

                    var buttons = new List<WhatsAppButton>
                    {
                        new WhatsAppButton { Id = "view_products", Title = "🛍️ تسوق الآن" },
                        new WhatsAppButton { Id = "contact_support", Title = "💬 الدعم" }
                    };
                    await SendButtonsMessageAsync(fromPhone, "هل تريد المساعدة؟", "اختر من القائمة", buttons);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ HandleMessage Error: {ex.Message}");
                await SendTextMessageAsync(fromPhone, "عذراً، حدث خطأ. يرجى المحاولة مرة أخرى.");
            }
        }

        // ✅ Handle Button Clicks
        public async Task HandleButtonClickAsync(string fromPhone, string buttonId)
        {
            try
            {
                _logger.LogInformation($"🔘 Button clicked: {buttonId} by {fromPhone}");

                switch (buttonId)
                {
                    case "view_products":
                    case "goto_website":
                        await SendTextMessageAsync(fromPhone,
                            "🛍️ *منتجاتنا المميزة*\n\n" +
                            "📱 iPhone 15 Pro - $999\n" +
                            "📱 Samsung Galaxy S24 - $899\n" +
                            "💻 MacBook Pro M3 - $1999\n" +
                            "🎧 AirPods Pro - $249\n\n" +
                            "🔗 *زيارة المتجر:*\n" +
                            "https://yourstore.com\n\n" +
                            "✨ شحن مجاني للطلبات فوق $100!");
                        break;

                    case "track_order":
                        await SendTextMessageAsync(fromPhone,
                            "📦 *تتبع طلبك*\n\n" +
                            "أرسل رقم الطلب (مثال: #12345)\n" +
                            "وسأعطيك آخر التحديثات! 🚀");
                        break;

                    case "contact_support":
                        await SendTextMessageAsync(fromPhone,
                            $"💬 *خدمة العملاء*\n\n" +
                            $"📞 رقم الدعم:\n{_supportNumber}\n\n" +
                            $"⏰ متاح 24/7\n" +
                            $"✅ أو اكتب رسالتك هنا وسنرد فوراً!");
                        break;

                    default:
                        var response = await _openAIService.GetChatResponseAsync(
                            $"المستخدم ضغط على زر: {buttonId}، كيف تساعده؟"
                        );
                        await SendTextMessageAsync(fromPhone, response);
                        break;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ HandleButton Error: {ex.Message}");
            }
        }

        // ✅ Send Order Confirmation
        public async Task SendOrderConfirmationAsync(string phoneNumber, int orderId, decimal amount)
        {
            try
            {
                var phone = phoneNumber.Replace("+", "").Replace(" ", "").Replace("-", "");
                
                if (!phone.StartsWith("20") && phone.Length == 11)
                {
                    phone = "20" + phone;
                }

                _logger.LogInformation($"📱 Sending order confirmation to: {phone}");

                var message = 
                    $"🎉 *تم تأكيد طلبك بنجاح!*\n\n" +
                    $"📦 رقم الطلب: #{orderId}\n" +
                    $"💰 المبلغ: ${amount:F2}\n" +
                    $"📅 التاريخ: {DateTime.UtcNow:dd/MM/yyyy HH:mm}\n\n" +
                    $"✅ سيتم الشحن خلال 24-48 ساعة\n" +
                    $"📍 يمكنك تتبع الطلب من حسابك";

                var sent = await SendTextMessageAsync(phone, message);

                if (sent)
                {
                    await Task.Delay(3000);

                    var buttons = new List<WhatsAppButton>
                    {
                        new WhatsAppButton { Id = "track_order", Title = "📦 تتبع الطلب" },
                        new WhatsAppButton { Id = "view_products", Title = "🛍️ تسوق المزيد" },
                        new WhatsAppButton { Id = "contact_support", Title = "💬 الدعم" }
                    };

                    await SendButtonsMessageAsync(phone, "ماذا تريد بعد؟", "اختر من القائمة", buttons);
                }

                _logger.LogInformation($"✅ Order confirmation process completed for {phone}");
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ SendOrderConfirmation Error: {ex.Message}\n{ex.StackTrace}");
            }
        }
    }

    public class WhatsAppButton
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
    }
}