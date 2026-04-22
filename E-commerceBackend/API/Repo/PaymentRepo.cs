// API/Repo/PaymentRepo.cs
using API.Database;
using API.Entities.paymentMethod;
using API.Repo.interfaceRepo;
using Microsoft.EntityFrameworkCore;

namespace API.Repo
{
    public class PaymentRepo : IPaymentRepo
    {
        private readonly DataContext _context;

        public PaymentRepo(DataContext context)
        {
            _context = context;
        }

        // ==================== PAYMENTS ====================
        public async Task<Payment?> GetPaymentByIdAsync(int id)
        {
            return await _context.Payments
                .Include(p => p.UserId)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Payment?> GetPaymentByOrderIdAsync(int orderId)
        {
            return await _context.Payments
                .Include(p => p.UserId)
                .FirstOrDefaultAsync(p => p.OrderId == orderId);
        }

        public async Task<List<Payment>> GetUserPaymentsAsync(string userId)
        {
            return await _context.Payments
                .Where(p => p.UserId == userId)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task<Payment> CreatePaymentAsync(Payment payment)
        {
            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();
            return payment;
        }

        public async Task UpdatePaymentAsync(Payment payment)
        {
            payment.UpdatedAt = DateTime.UtcNow;
            _context.Payments.Update(payment);
            await _context.SaveChangesAsync();
        }

        // public async Task<string> GenerateTransactionNumberAsync()
        // {
        //     var date = DateTime.UtcNow;
        //     var prefix = $"TXN-{date:yyyyMMdd}";
            
        //     var lastTransaction = await _context.PaymentTransactions
        //         .Where(t => t.TransactionNumber.StartsWith(prefix))
        //         .OrderByDescending(t => t.TransactionNumber)
        //         .FirstOrDefaultAsync();

        //     int sequence = 1;
        //     if (lastTransaction != null)
        //     {
        //         var lastSequence = lastTransaction.TransactionNumber.Split('-').Last();
        //         if (int.TryParse(lastSequence, out int num))
        //         {
        //             sequence = num + 1;
        //         }
        //     }

        //     return $"{prefix}-{sequence:D4}";
        // }

        // ==================== PAYMENT METHODS ====================
        public async Task<List<PaymentMethod>> GetActivePaymentMethodsAsync()
        {
            return await _context.PaymentMethods
                .Where(pm => pm.IsActive)
                .OrderBy(pm => pm.DisplayOrder)
                .ToListAsync();
        }

        public async Task<PaymentMethod?> GetPaymentMethodByIdAsync(int id)
        {
            return await _context.PaymentMethods.FindAsync(id);
        }

        public async Task<PaymentMethod?> GetPaymentMethodByNameAsync(string name)
        {
            return await _context.PaymentMethods
                .FirstOrDefaultAsync(pm => pm.Name.ToLower() == name.ToLower());
        }

        // ==================== PAYMENT TRANSACTIONS ====================
        // public async Task<PaymentTransaction> CreateTransactionAsync(PaymentTransaction transaction)
        // {
        //     _context.PaymentTransactions.Add(transaction);
        //     await _context.SaveChangesAsync();
        //     return transaction;
        // }

        // public async Task<PaymentTransaction?> GetTransactionByIdAsync(int id)
        // {
        //     return await _context.PaymentTransactions
        //         .Include(t => t.PaymentMethod)
        //         .FirstOrDefaultAsync(t => t.Id == id);
        // }

        // public async Task UpdateTransactionAsync(PaymentTransaction transaction)
        // {
        //     _context.PaymentTransactions.Update(transaction);
        //     await _context.SaveChangesAsync();
        // }

        // ==================== USER PAYMENT METHODS ====================
        public async Task<List<UserPaymentMethod>> GetUserPaymentMethodsAsync(string userId)
        {
            return await _context.UserPaymentMethods
                .Include(upm => upm.PaymentMethod)
                .Where(upm => upm.UserId == userId)
                .OrderByDescending(upm => upm.IsDefault)
                .ThenByDescending(upm => upm.LastUsedAt)
                .ToListAsync();
        }

        public async Task<UserPaymentMethod?> GetUserPaymentMethodByIdAsync(int id)
        {
            return await _context.UserPaymentMethods
                .Include(upm => upm.PaymentMethod)
                .FirstOrDefaultAsync(upm => upm.Id == id);
        }

        public async Task<UserPaymentMethod> AddUserPaymentMethodAsync(UserPaymentMethod method)
        {
            _context.UserPaymentMethods.Add(method);
            await _context.SaveChangesAsync();
            return method;
        }

        public async Task UpdateUserPaymentMethodAsync(UserPaymentMethod method)
        {
            _context.UserPaymentMethods.Update(method);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteUserPaymentMethodAsync(int id)
        {
            var method = await _context.UserPaymentMethods.FindAsync(id);
            if (method != null)
            {
                _context.UserPaymentMethods.Remove(method);
                await _context.SaveChangesAsync();
            }
        }
    }
}