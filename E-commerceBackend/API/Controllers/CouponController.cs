// API/Controllers/CouponController.cs - COMPLETE FIXED VERSION
using API.DTOS.CouponsDTo;
using API.services.interfaceService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CouponController : ControllerBase
    {
        private readonly ICouponService _couponService;
        private readonly IEmailServiceCoupons _emailService;
        private readonly ILogger<CouponController> _logger;

        public CouponController(
            ICouponService couponService,
            IEmailServiceCoupons emailService,
            ILogger<CouponController> logger)
        {
            _couponService = couponService;
            _emailService = emailService;
            _logger = logger;
        }

        private string GetUserId() => User?.Identity?.Name ?? "guest";

        // ==================== Public Endpoints ====================

        [HttpPost("validate")]
        public async Task<IActionResult> ValidateCoupon([FromBody] ValidateCouponDto dto)
        {
            _logger.LogInformation($"🔍 Validating coupon: {dto.Code}");
            
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var (success, message, data) = await _couponService.ValidateCouponAsync(GetUserId(), dto);
            
            if (!success)
            {
                _logger.LogWarning($"❌ Coupon validation failed: {message}");
                return BadRequest(new { message });
            }

            _logger.LogInformation($"✅ Coupon validated successfully: {dto.Code}");
            return Ok(new { result = data, message });
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCoupons()
        {
            _logger.LogInformation("📋 Getting all coupons");
            
            var (success, message, data) = await _couponService.GetAllCouponsAsync();
            
            if (!success)
            {
                _logger.LogError($"❌ Failed to get coupons: {message}");
                return BadRequest(new { message });
            }

            _logger.LogInformation($"✅ Retrieved {data.Count} coupons");
            return Ok(new { coupons = data, message });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCouponById(int id)
        {
            _logger.LogInformation($"🔍 Getting coupon by ID: {id}");
            
            var (success, message, data) = await _couponService.GetCouponByIdAsync(id);
            
            if (!success)
            {
                _logger.LogWarning($"❌ Coupon not found: {id}");
                return NotFound(new { message });
            }

            _logger.LogInformation($"✅ Coupon retrieved: {data.Code}");
            return Ok(new { coupon = data, message });
        }

        [HttpGet("by-code/{code}")]
        public async Task<IActionResult> GetCouponByCode(string code)
        {
            _logger.LogInformation($"🔍 Getting coupon by code: {code}");
            
            var (success, message, data) = await _couponService.GetCouponByCodeAsync(code);
            
            if (!success)
            {
                _logger.LogWarning($"❌ Coupon not found: {code}");
                return NotFound(new { message });
            }

            _logger.LogInformation($"✅ Coupon found: {code}");
            return Ok(new { coupon = data, message });
        }

        // ==================== Admin Endpoints ====================

 // في CouponController - CreateCoupon
[Authorize(Roles = "Admin")]
[HttpPost]
public async Task<IActionResult> CreateCoupon([FromBody] CreateCouponDto dto)
{
    try
    {
        // 1. أنشئ الكوبون أولاً - ده هيشتغل دايماً
        var (success, message, data) = await _couponService.CreateCouponAsync(dto);
        
        if (!success)
        {
            return BadRequest(new { message });
        }

        _logger.LogInformation($"✅ Coupon created successfully: {data.Code} (ID: {data.Id})");

        // 2. حاول ترسل الإيميلات في الخلفية - مش شرط
        if (dto.SendToEmails.Any())
        {
            _ = Task.Run(async () => 
            {
                try
                {
                    foreach (var email in dto.SendToEmails)
                    {
                        await _emailService.SendCouponEmailAsync(
                            email, data.Code, data.Description, data.DiscountValue);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError($"📧 Background email error: {ex.Message}");
                    // مش مشكلة - الكوبون اتعمل!
                }
            });
        }

        return Ok(new { coupon = data, message = "Coupon created successfully" });
    }
    catch (Exception ex)
    {
        _logger.LogError($"💥 Exception: {ex.Message}");
        return StatusCode(500, new { message = "Internal server error" });
    }
}

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCoupon(int id, [FromBody] UpdateCouponDto dto)
        {
            _logger.LogInformation($"🔄 Updating coupon ID: {id}");
            
            if (id != dto.Id)
            {
                return BadRequest(new { message = "ID mismatch" });
            }

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("❌ Invalid model state for update");
                return BadRequest(ModelState);
            }

            try
            {
                var (success, message) = await _couponService.UpdateCouponAsync(id, dto);
                
                if (!success)
                {
                    _logger.LogWarning($"❌ Failed to update coupon: {message}");
                    return BadRequest(new { message });
                }

                _logger.LogInformation($"✅ Coupon updated successfully: {id}");
                return Ok(new { message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"💥 Exception updating coupon: {ex.Message}");
                return StatusCode(500, new { message = "Internal server error", details = ex.Message });
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCoupon(int id)
        {
            _logger.LogInformation($"🗑️ Deleting coupon ID: {id}");
            
            try
            {
                var (success, message) = await _couponService.DeleteCouponAsync(id);
                
                if (!success)
                {
                    _logger.LogWarning($"❌ Failed to delete coupon: {message}");
                    return BadRequest(new { message });
                }

                _logger.LogInformation($"✅ Coupon deleted successfully: {id}");
                return Ok(new { message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"💥 Exception deleting coupon: {ex.Message}");
                return StatusCode(500, new { message = "Internal server error" });
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("send-emails")]
        public async Task<IActionResult> SendCouponEmails([FromBody] SendCouponEmailDto dto)
        {
            _logger.LogInformation($"📧 Sending coupon {dto.CouponCode} to {dto.Emails.Count} email(s)");

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                // Get coupon details first
                var (success, _, coupon) = await _couponService.GetCouponByCodeAsync(dto.CouponCode);
                
                if (!success || coupon == null)
                {
                    _logger.LogWarning($"❌ Coupon not found: {dto.CouponCode}");
                    return BadRequest(new { message = "Coupon not found" });
                }

                int successCount = 0;
                int failCount = 0;

                // Send to each email
                foreach (var email in dto.Emails)
                {
                    _logger.LogInformation($"📤 Sending to: {email}");
                    
                    var emailSent = await _emailService.SendCouponEmailAsync(
                        email,
                        coupon.Code,
                        coupon.Description,
                        coupon.DiscountValue
                    );

                    if (emailSent)
                    {
                        successCount++;
                        _logger.LogInformation($"✅ Email sent to {email}");
                    }
                    else
                    {
                        failCount++;
                        _logger.LogWarning($"❌ Failed to send email to {email}");
                    }
                }

                _logger.LogInformation($"📊 Email summary: {successCount} sent, {failCount} failed");

                return Ok(new 
                { 
                    message = $"Coupon sent to {successCount} email(s)", 
                    successCount,
                    failCount 
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"💥 Exception sending emails: {ex.Message}");
                return StatusCode(500, new { message = "Failed to send emails", details = ex.Message });
            }
        }
    }
}