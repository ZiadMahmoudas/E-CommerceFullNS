// API/Services/Implementation/EmailService.cs
using System.Net;
using System.Net.Mail;
using API.services.interfaceService;
using Microsoft.Extensions.Logging;

namespace API.Services.Implementation
{
    public class EmailServiceCoupons : IEmailServiceCoupons
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailServiceCoupons> _logger; // ✅ التصحيح هنا

        public EmailServiceCoupons(IConfiguration configuration, ILogger<EmailServiceCoupons> logger) // ✅ والتغيير هنا
        {
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<bool> SendCouponEmailAsync(string toEmail, string couponCode, string description, decimal discountValue)
        {
            try
            {
                var smtpServer = _configuration["GmailSmtp:SmtpServer"] ?? "smtp.gmail.com";
                var port = int.Parse(_configuration["GmailSmtp:Port"] ?? "587");
                var senderEmail = _configuration["GmailSmtp:SenderEmail"];
                var senderPassword = _configuration["GmailSmtp:SenderPassword"];

                // ✅ إذا الإيميلات مش شغالة، استمر في إنشاء الكوبون
                if (string.IsNullOrEmpty(senderEmail) || string.IsNullOrEmpty(senderPassword))
                {
                    _logger.LogWarning("📧 Email credentials missing - skipping email send but creating coupon");
                    return true; // أهم حاجة!
                }

                using var client = new SmtpClient(smtpServer, port)
                {
                    EnableSsl = true,
                    Credentials = new NetworkCredential(senderEmail, senderPassword),
                    Timeout = 10000
                };

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(senderEmail!, "Your Store"),
                    Subject = "🎉 Special Coupon Just For You!",
                    Body = GetCouponEmailTemplate(couponCode, description, discountValue),
                    IsBodyHtml = true
                };

                mailMessage.To.Add(toEmail);

                await client.SendMailAsync(mailMessage);
                
                _logger.LogInformation($"✅ Coupon email sent to {toEmail}");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error sending email: {ex.Message}");
                // ✅ رجع true عشان الكوبون يتعمل برضه
                return true;
            }
        }

        private string GetCouponEmailTemplate(string code, string description, decimal value)
        {
            return $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; background: #f4f4f4; padding: 20px; }}
        .container {{ max-width: 600px; margin: 0 auto; background: white; border-radius: 10px; overflow: hidden; box-shadow: 0 4px 12px rgba(0,0,0,0.1); }}
        .header {{ background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); padding: 40px; text-align: center; color: white; }}
        .header h1 {{ margin: 0; font-size: 28px; }}
        .content {{ padding: 40px; }}
        .coupon-code {{ background: #f8f9fa; border: 2px dashed #667eea; padding: 20px; text-align: center; border-radius: 8px; margin: 20px 0; }}
        .coupon-code h2 {{ margin: 0; color: #667eea; font-size: 32px; letter-spacing: 2px; }}
        .description {{ color: #666; line-height: 1.6; }}
        .cta-button {{ display: inline-block; background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); color: white; padding: 15px 40px; text-decoration: none; border-radius: 6px; margin-top: 20px; font-weight: bold; }}
        .footer {{ background: #f8f9fa; padding: 20px; text-align: center; color: #999; font-size: 12px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>🎁 Special Offer For You!</h1>
        </div>
        <div class='content'>
            <p class='description'>{description}</p>
            <div class='coupon-code'>
                <p style='margin: 0; color: #999; font-size: 14px;'>Your Coupon Code:</p>
                <h2>{code}</h2>
                <p style='margin: 10px 0 0; color: #667eea; font-weight: bold;'>Save {value}%!</p>
            </div>
            <p style='text-align: center;'>
                <a href='https://localhost:4200/Products' class='cta-button'>Shop Now</a>
            </p>
        </div>
        <div class='footer'>
            <p>This coupon expires soon. Don't miss out!</p>
            <p>&copy; 2025 Your Store. All rights reserved.</p>
        </div>
    </div>
</body>
</html>";
        }
    }
}