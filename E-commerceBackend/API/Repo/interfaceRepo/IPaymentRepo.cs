// API/Repo/InterfaceRepo/IPaymentRepo.cs
using API.Entities.paymentMethod;

namespace API.Repo.interfaceRepo
{
    public interface IPaymentRepo
    {
        Task<Payment?> GetPaymentByIdAsync(int id);
        Task<Payment?> GetPaymentByOrderIdAsync(int orderId);
        Task<List<Payment>> GetUserPaymentsAsync(string userId);
        Task<Payment> CreatePaymentAsync(Payment payment);
        Task UpdatePaymentAsync(Payment payment);
        // Task<string> GenerateTransactionNumberAsync();
        
        // Payment Methods
        Task<List<PaymentMethod>> GetActivePaymentMethodsAsync();
        Task<PaymentMethod?> GetPaymentMethodByIdAsync(int id);
        Task<PaymentMethod?> GetPaymentMethodByNameAsync(string name);
        
        // Payment Transactions
        // Task<PaymentTransaction> CreateTransactionAsync(PaymentTransaction transaction);
        // Task<PaymentTransaction?> GetTransactionByIdAsync(int id);
        // Task UpdateTransactionAsync(PaymentTransaction transaction);
        
        // User Payment Methods
        Task<List<UserPaymentMethod>> GetUserPaymentMethodsAsync(string userId);
        Task<UserPaymentMethod?> GetUserPaymentMethodByIdAsync(int id);
        Task<UserPaymentMethod> AddUserPaymentMethodAsync(UserPaymentMethod method);
        Task UpdateUserPaymentMethodAsync(UserPaymentMethod method);
        Task DeleteUserPaymentMethodAsync(int id);
    }
}