// API/Services/InterfaceService/IPaymentService.cs
using API.Entities.paymentMethod;

namespace API.services.interfaceService
{
    public interface IPaymentService
    {
        // Payment Processing
        Task<(bool success, string message, PaymentDto? data)> ProcessPaymentAsync(string userId, CreatePaymentDto dto);
        Task<(bool success, string message, PaymentIntentDto? data)> CreatePaymentIntentAsync(string userId, decimal amount);
        Task<(bool success, string message)> ConfirmPaymentAsync(int paymentId, string paymentIntentId);
        
        // Vodafone Cash
        Task<(bool success, string message, int paymentId)> RequestVodafoneCashPaymentAsync(string userId, VodafoneCashRequestDto dto);
        Task<(bool success, string message)> VerifyVodafoneCashOTPAsync(VodafoneCashVerifyDto dto);
        
        // Payment Methods
        Task<(bool success, string message, List<PaymentMethod> data)> GetActivePaymentMethodsAsync();
        
        // User Payment Methods
        Task<(bool success, string message, List<UserPaymentMethod> data)> GetUserPaymentMethodsAsync(string userId);
        Task<(bool success, string message)> AddUserPaymentMethodAsync(string userId, UserPaymentMethod method);
        Task<(bool success, string message)> DeleteUserPaymentMethodAsync(string userId, int methodId);
        
        // Payment History
        Task<(bool success, string message, List<PaymentDto> data)> GetUserPaymentHistoryAsync(string userId);
    }
}