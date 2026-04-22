// API/Controllers/WhatsAppWebhookController.cs - ✅ FIXED
using API.Services;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WhatsAppWebhookController : ControllerBase
    {
        private readonly ILogger<WhatsAppWebhookController> _logger;
        private readonly IConfiguration _configuration;
        private readonly IServiceScopeFactory _scopeFactory; // ✅ NEW

        public WhatsAppWebhookController(
            ILogger<WhatsAppWebhookController> logger,
            IConfiguration configuration,
            IServiceScopeFactory scopeFactory) // ✅ Added
        {
            _logger = logger;
            _configuration = configuration;
            _scopeFactory = scopeFactory;
        }

        [HttpGet]
        public IActionResult VerifyWebhook(
            [FromQuery(Name = "hub.mode")] string mode,
            [FromQuery(Name = "hub.verify_token")] string token,
            [FromQuery(Name = "hub.challenge")] string challenge)
        {
            var verifyToken = _configuration["WhatsApp:WebhookVerifyToken"];
            
            _logger.LogWarning($"🔐 Webhook verification attempt:");
            _logger.LogWarning($"   Mode: {mode}");
            _logger.LogWarning($"   Token: {token}");
            _logger.LogWarning($"   Challenge: {challenge}");

            if (mode == "subscribe" && token == verifyToken)
            {
                _logger.LogInformation($"✅ Webhook verified successfully!");
                return Content(challenge, "text/plain");
            }

            _logger.LogError($"❌ Webhook verification FAILED!");
            return Unauthorized(new { error = "Invalid verify token" });
        }

        [HttpPost]
        public async Task<IActionResult> ReceiveMessage([FromBody] WhatsAppWebhookPayload payload)
        {
            try
            {
                _logger.LogInformation($"📨 Webhook POST received");

                if (payload?.Entry == null || !payload.Entry.Any())
                {
                    _logger.LogWarning("⚠️ Empty webhook payload");
                    return Ok(new { status = "no_data" });
                }

                foreach (var entry in payload.Entry)
                {
                    foreach (var change in entry.Changes ?? new List<Change>())
                    {
                        var value = change.Value;
                        if (value?.Messages == null) continue;

                        foreach (var message in value.Messages)
                        {
                            var fromPhone = message.From;
                            var messageType = message.Type;

                            _logger.LogInformation($"📱 Message from {fromPhone} (Type: {messageType})");

                            // ✅ Handle Text Messages with new scope
                            if (messageType == "text" && message.Text?.Body != null)
                            {
                                var messageBody = message.Text.Body;
                                
                                _ = Task.Run(async () =>
                                {
                                    try
                                    {
                                        using var scope = _scopeFactory.CreateScope();
                                        var whatsAppService = scope.ServiceProvider.GetRequiredService<WhatsAppService>();
                                        
                                        await whatsAppService.HandleIncomingMessageAsync(
                                            fromPhone, 
                                            messageBody
                                        );
                                    }
                                    catch (Exception ex)
                                    {
                                        _logger.LogError($"❌ Error handling message: {ex.Message}");
                                    }
                                });
                            }

                            // ✅ Handle Button Clicks with new scope
                            else if (messageType == "interactive" && 
                                     message.Interactive?.ButtonReply?.Id != null)
                            {
                                var buttonId = message.Interactive.ButtonReply.Id;
                                
                                _ = Task.Run(async () =>
                                {
                                    try
                                    {
                                        using var scope = _scopeFactory.CreateScope();
                                        var whatsAppService = scope.ServiceProvider.GetRequiredService<WhatsAppService>();
                                        
                                        await whatsAppService.HandleButtonClickAsync(
                                            fromPhone, 
                                            buttonId
                                        );
                                    }
                                    catch (Exception ex)
                                    {
                                        _logger.LogError($"❌ Error handling button: {ex.Message}");
                                    }
                                });
                            }
                        }
                    }
                }

                return Ok(new { status = "received" });
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Webhook error: {ex.Message}\n{ex.StackTrace}");
                return Ok(new { status = "error", message = ex.Message });
            }
        }
    }

    // Webhook Payload Models
    public class WhatsAppWebhookPayload
    {
        public List<Entry> Entry { get; set; } = new();
    }

    public class Entry
    {
        public List<Change> Changes { get; set; } = new();
    }

    public class Change
    {
        public Value Value { get; set; } = new();
    }

    public class Value
    {
        public List<Message> Messages { get; set; } = new();
    }

    public class Message
    {
        public string From { get; set; } = "";
        public string Type { get; set; } = "";
        public TextMessage? Text { get; set; }
        public Interactive? Interactive { get; set; }
    }

    public class TextMessage
    {
        public string Body { get; set; } = "";
    }

    public class Interactive
    {
        public ButtonReply? ButtonReply { get; set; }
    }

    public class ButtonReply
    {
        public string Id { get; set; } = "";
    }
}