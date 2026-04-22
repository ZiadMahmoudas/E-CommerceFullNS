using System.Net;
using System.Net.Mail;
using API.services.interfaceService;

namespace API.services
{
public class GmailEmailService : IEmailOTPService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<GmailEmailService> _logger;

        public GmailEmailService(IConfiguration configuration, ILogger<GmailEmailService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<bool> SendOtpEmailAsync(string toEmail, string userName, string otp)
        {
            try
            {
                var fromEmail = _configuration["GmailSmtp:UserName"];
                var password = _configuration["GmailSmtp:Password"];

                if (string.IsNullOrEmpty(fromEmail) || string.IsNullOrEmpty(password))
                {
                    _logger.LogError("Gmail credentials not configured");
                    return false;
                }

                using var mailMessage = new MailMessage
                {
                    From = new MailAddress(fromEmail, "Your App Name"),
                    Subject = "Password Reset OTP - Your App",
                    Body = GetOtpEmailTemplate(userName, otp),
                    IsBodyHtml = true
                };

                mailMessage.To.Add(toEmail);

                using var smtpClient = new SmtpClient("smtp.gmail.com", 587)
                {
                    EnableSsl = true,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(fromEmail, password)
                };

                await smtpClient.SendMailAsync(mailMessage);
                _logger.LogInformation($"OTP email sent successfully to {toEmail}");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to send OTP email to {toEmail}: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> SendWelcomeEmailAsync(string toEmail, string userName)
        {
            try
            {
                var fromEmail = _configuration["Gmail:UserName"];
                var password = _configuration["Gmail:Password"];

                if (string.IsNullOrEmpty(fromEmail) || string.IsNullOrEmpty(password))
                {
                    _logger.LogError("Gmail credentials not configured");
                    return false;
                }

                using var mailMessage = new MailMessage
                {
                    From = new MailAddress(fromEmail, "Your App Name"),
                    Subject = "Welcome to Your App! 🎉",
                    Body = GetWelcomeEmailTemplate(userName),
                    IsBodyHtml = true
                };

                mailMessage.To.Add(toEmail);

                using var smtpClient = new SmtpClient("smtp.gmail.com", 587)
                {
                    EnableSsl = true,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(fromEmail, password)
                };

                await smtpClient.SendMailAsync(mailMessage);
                _logger.LogInformation($"Welcome email sent successfully to {toEmail}");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to send welcome email to {toEmail}: {ex.Message}");
                return false;
            }
        }

        private string GetOtpEmailTemplate(string userName, string otp)
        {
            return $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; background-color: #f4f4f4; margin: 0; padding: 20px; }}
        .container {{ max-width: 600px; margin: 0 auto; background-color: #ffffff; padding: 30px; border-radius: 10px; box-shadow: 0 2px 5px rgba(0,0,0,0.1); }}
        .header {{ text-align: center; color: #333; margin-bottom: 30px; }}
        .otp-box {{ background-color: #f8f9fa; border: 2px dashed #007bff; border-radius: 8px; padding: 20px; text-align: center; margin: 30px 0; }}
        .otp-code {{ font-size: 32px; font-weight: bold; color: #007bff; letter-spacing: 5px; font-family: 'Courier New', monospace; }}
        .info {{ color: #666; line-height: 1.6; margin: 20px 0; }}
        .warning {{ background-color: #fff3cd; border-left: 4px solid #ffc107; padding: 15px; margin: 20px 0; color: #856404; }}
        .footer {{ text-align: center; color: #999; font-size: 12px; margin-top: 30px; border-top: 1px solid #eee; padding-top: 20px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>🔐 Password Reset Request</h1>
        </div>
        
        <p class='info'>Hello <strong>{userName}</strong>,</p>
        
        <p class='info'>We received a request to reset your password. Use the following OTP code to proceed:</p>
        
        <div class='otp-box'>
            <div class='otp-code'>{otp}</div>
        </div>
        
        <p class='info'>This code will expire in <strong>10 minutes</strong>.</p>
        
        <div class='warning'>
            <strong>⚠️ Security Notice:</strong> If you didn't request this password reset, please ignore this email. Your account remains secure.
        </div>
        
        <div class='footer'>
            <p>This is an automated message, please do not reply.</p>
            <p>&copy; 2025 Your App. All rights reserved.</p>
        </div>
    </div>
</body>
</html>";
        }

        private string GetWelcomeEmailTemplate(string userName)
        {
            return $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; background-color: #f4f4f4; margin: 0; padding: 20px; }}
        .container {{ max-width: 600px; margin: 0 auto; background-color: #ffffff; padding: 30px; border-radius: 10px; box-shadow: 0 2px 5px rgba(0,0,0,0.1); }}
        .header {{ text-align: center; color: #333; margin-bottom: 30px; }}
        .welcome-box {{ background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); border-radius: 8px; padding: 30px; text-align: center; color: white; margin: 20px 0; }}
        .info {{ color: #666; line-height: 1.6; margin: 20px 0; }}
        .footer {{ text-align: center; color: #999; font-size: 12px; margin-top: 30px; border-top: 1px solid #eee; padding-top: 20px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>🎉 Welcome Aboard!</h1>
        </div>
        
        <div class='welcome-box'>
            <h2>Hello {userName}!</h2>
            <p style='font-size: 18px;'>Thank you for joining us. We're excited to have you!</p>
        </div>
        
        <p class='info'>Your account has been successfully created. You can now access all features of our platform.</p>
        
        <p class='info'>If you have any questions, feel free to reach out to our support team.</p>
        
        <div class='footer'>
            <p>&copy; 2025 Your App. All rights reserved.</p>
        </div>
    </div>
</body>
</html>";
        }
    }
}