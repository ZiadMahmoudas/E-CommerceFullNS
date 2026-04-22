// API/Controllers/WhatsAppTestController.cs
using API.Services;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WhatsAppTestController : ControllerBase
    {
        private readonly WhatsAppService _whatsAppService;
        private readonly ILogger<WhatsAppTestController> _logger;

        public WhatsAppTestController(
            WhatsAppService whatsAppService,
            ILogger<WhatsAppTestController> logger)
        {
            _whatsAppService = whatsAppService;
            _logger = logger;
        }

        // ✅ Test 1: Send Simple Text Message
        [HttpPost("send-text")]
        public async Task<IActionResult> SendTestMessage([FromBody] TestMessageDto dto)
        {
            try
            {
                _logger.LogWarning($"🧪 TEST: Sending message to {dto.PhoneNumber}");
                _logger.LogWarning($"📝 Message: {dto.Message}");

                var success = await _whatsAppService.SendTextMessageAsync(
                    dto.PhoneNumber, 
                    dto.Message
                );

                if (success)
                {
                    _logger.LogInformation($"✅ TEST: Message sent successfully!");
                    return Ok(new { 
                        success = true, 
                        message = "WhatsApp message sent successfully!",
                        phone = dto.PhoneNumber
                    });
                }
                else
                {
                    _logger.LogError($"❌ TEST: Failed to send message");
                    return BadRequest(new { 
                        success = false, 
                        message = "Failed to send WhatsApp message. Check logs for details."
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ TEST Exception: {ex.Message}\n{ex.StackTrace}");
                return StatusCode(500, new { 
                    success = false, 
                    message = ex.Message,
                    stackTrace = ex.StackTrace
                });
            }
        }

        // ✅ Test 2: Send Buttons Message
        [HttpPost("send-buttons")]
        public async Task<IActionResult> SendTestButtons([FromBody] TestMessageDto dto)
        {
            try
            {
                _logger.LogWarning($"🧪 TEST: Sending buttons to {dto.PhoneNumber}");

                var buttons = new List<WhatsAppButton>
                {
                    new WhatsAppButton { Id = "test_btn_1", Title = "✅ زر تجريبي 1" },
                    new WhatsAppButton { Id = "test_btn_2", Title = "🔵 زر تجريبي 2" },
                    new WhatsAppButton { Id = "test_btn_3", Title = "🟢 زر تجريبي 3" }
                };

                var success = await _whatsAppService.SendButtonsMessageAsync(
                    dto.PhoneNumber,
                    "اختبار الأزرار",
                    "هذه رسالة تجريبية مع أزرار تفاعلية",
                    buttons
                );

                if (success)
                {
                    return Ok(new { 
                        success = true, 
                        message = "Buttons sent successfully!" 
                    });
                }
                else
                {
                    return BadRequest(new { 
                        success = false, 
                        message = "Failed to send buttons" 
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ TEST Exception: {ex.Message}");
                return StatusCode(500, new { message = ex.Message });
            }
        }

        // ✅ Test 3: Check Configuration
        [HttpGet("check-config")]
        public IActionResult CheckConfig([FromServices] IConfiguration config)
        {
            try
            {
                var phoneNumberId = config["WhatsApp:PhoneNumberId"];
                var accessToken = config["WhatsApp:AccessToken"];
                var supportNumber = config["WhatsApp:SupportNumber"];

                _logger.LogWarning($"🔍 Configuration Check:");
                _logger.LogWarning($"   PhoneNumberId: {phoneNumberId}");
                _logger.LogWarning($"   AccessToken: {accessToken?.Substring(0, 20)}...");
                _logger.LogWarning($"   SupportNumber: {supportNumber}");

                return Ok(new
                {
                    phoneNumberId = phoneNumberId,
                    accessTokenLength = accessToken?.Length ?? 0,
                    accessTokenPrefix = accessToken?.Substring(0, Math.Min(20, accessToken.Length)),
                    supportNumber = supportNumber,
                    configured = !string.IsNullOrEmpty(phoneNumberId) && 
                                !string.IsNullOrEmpty(accessToken)
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        // ✅ Test 4: Test Order Confirmation Flow
        [HttpPost("test-order-confirmation")]
        public async Task<IActionResult> TestOrderConfirmation([FromBody] TestOrderDto dto)
        {
            try
            {
                _logger.LogWarning($"🧪 TEST: Order confirmation to {dto.PhoneNumber}");

                // Clean phone number
                var phone = dto.PhoneNumber.Replace("+", "").Replace(" ", "").Replace("-", "");
                
                _logger.LogWarning($"📱 Original phone: {dto.PhoneNumber}");
                _logger.LogWarning($"📱 Cleaned phone: {phone}");

                // Add Egypt code if needed
                if (!phone.StartsWith("20") && phone.Length == 11)
                {
                    phone = "20" + phone;
                    _logger.LogWarning($"📱 Phone with code: {phone}");
                }

                var message = 
                    $"🎉 *تم تأكيد طلبك بنجاح!*\n\n" +
                    $"📦 رقم الطلب: #{dto.OrderId}\n" +
                    $"💰 المبلغ: ${dto.Amount:F2}\n" +
                    $"📅 {DateTime.UtcNow:dd/MM/yyyy HH:mm}\n\n" +
                    $"✅ سيتم الشحن خلال 24-48 ساعة\n" +
                    $"📍 يمكنك تتبع الطلب من حسابك";

                _logger.LogWarning($"📝 Sending message:\n{message}");

                var sent = await _whatsAppService.SendTextMessageAsync(phone, message);

                if (sent)
                {
                    _logger.LogInformation($"✅ TEST: Order confirmation sent!");

                    await Task.Delay(3000);

                    var buttons = new List<WhatsAppButton>
                    {
                        new WhatsAppButton { Id = "track_order", Title = "📦 تتبع الطلب" },
                        new WhatsAppButton { Id = "view_products", Title = "🛍️ تسوق المزيد" },
                        new WhatsAppButton { Id = "contact_support", Title = "💬 الدعم" }
                    };

                    await _whatsAppService.SendButtonsMessageAsync(
                        phone, "ماذا تريد بعد؟", "اختر من القائمة", buttons);

                    return Ok(new { 
                        success = true, 
                        message = "Order confirmation sent!",
                        sentToPhone = phone
                    });
                }
                else
                {
                    _logger.LogError($"❌ TEST: Failed to send order confirmation");
                    return BadRequest(new { 
                        success = false, 
                        message = "Failed to send order confirmation" 
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ TEST Exception: {ex.Message}\n{ex.StackTrace}");
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }

    public class TestMessageDto
    {
        public string PhoneNumber { get; set; } = "";
        public string Message { get; set; } = "🧪 هذه رسالة تجريبية من API";
    }

    public class TestOrderDto
    {
        public string PhoneNumber { get; set; } = "";
        public int OrderId { get; set; } = 12345;
        public decimal Amount { get; set; } = 99.99m;
    }
}