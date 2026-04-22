// API/Controllers/PaymentController.cs - FIXED
using API.Entities.paymentMethod;
using API.services.interfaceService;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _paymentService;
        private readonly ILogger<PaymentController> _logger;

        public PaymentController(IPaymentService paymentService, ILogger<PaymentController> logger)
        {
            _paymentService = paymentService;
            _logger = logger;
        }

        private string GetUserId() => User?.Identity?.Name ?? "guest";

        // ✅ FIXED: Create Payment Intent - يستقبل object كامل
        [HttpPost("intent")]
        public async Task<IActionResult> CreatePaymentIntent([FromBody] CreatePaymentIntentRequest request)
        {
            _logger.LogInformation($"💳 Creating payment intent for amount: {request.Amount}");

            var (success, message, data) = await _paymentService.CreatePaymentIntentAsync(GetUserId(), request.Amount);

            if (!success)
                return BadRequest(new { message });

            return Ok(new { data, message });
        }

        // ✅ Process Payment
        [HttpPost]
        public async Task<IActionResult> ProcessPayment([FromBody] CreatePaymentDto dto)
        {
            _logger.LogInformation("💳 Processing payment");

            var (success, message, data) = await _paymentService.ProcessPaymentAsync(GetUserId(), dto);

            if (!success)
                return BadRequest(new { message });

            return Ok(new { payment = data, message });
        }

        // ✅ Confirm Payment
        [HttpPost("{id}/confirm")]
        public async Task<IActionResult> ConfirmPayment(int id, [FromBody] ConfirmPaymentRequest request)
        {
            var (success, message) = await _paymentService.ConfirmPaymentAsync(id, request.PaymentIntentId);

            if (!success)
                return BadRequest(new { message });

            return Ok(new { message });
        }

        // ✅ Vodafone Cash - Request Payment
        [HttpPost("vodafone-cash/request")]
        public async Task<IActionResult> RequestVodafoneCashPayment([FromBody] VodafoneCashRequestDto dto)
        {
            var (success, message, paymentId) = await _paymentService.RequestVodafoneCashPaymentAsync(GetUserId(), dto);

            if (!success)
                return BadRequest(new { message });

            return Ok(new { paymentId, message });
        }

        // ✅ Vodafone Cash - Verify OTP
        [HttpPost("vodafone-cash/verify")]
        public async Task<IActionResult> VerifyVodafoneCashOTP([FromBody] VodafoneCashVerifyDto dto)
        {
            var (success, message) = await _paymentService.VerifyVodafoneCashOTPAsync(dto);

            if (!success)
                return BadRequest(new { message });

            return Ok(new { message });
        }

        // ✅ Get Active Payment Methods
        [HttpGet("methods")]
        public async Task<IActionResult> GetPaymentMethods()
        {
            var (success, message, data) = await _paymentService.GetActivePaymentMethodsAsync();

            if (!success)
                return BadRequest(new { message });

            return Ok(new { methods = data, message });
        }

        // ✅ Get User Payment Methods
        [HttpGet("user-methods")]
        public async Task<IActionResult> GetUserPaymentMethods()
        {
            var (success, message, data) = await _paymentService.GetUserPaymentMethodsAsync(GetUserId());

            if (!success)
                return BadRequest(new { message });

            return Ok(new { methods = data, message });
        }

        // ✅ Get Payment History
        [HttpGet("history")]
        public async Task<IActionResult> GetPaymentHistory()
        {
            var (success, message, data) = await _paymentService.GetUserPaymentHistoryAsync(GetUserId());

            if (!success)
                return BadRequest(new { message });

            return Ok(new { payments = data, message });
        }
    }

    // ✅ Request Models
    public class CreatePaymentIntentRequest
    {
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "usd";
    }

    public class ConfirmPaymentRequest
    {
        public string PaymentIntentId { get; set; } = string.Empty;
    }
}