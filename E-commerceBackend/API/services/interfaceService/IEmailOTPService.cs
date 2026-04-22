

namespace API.services.interfaceService
{
     public interface IEmailOTPService
    {
        Task<bool> SendOtpEmailAsync(string toEmail, string userName, string otp);
        Task<bool> SendWelcomeEmailAsync(string toEmail, string userName);
    }
}