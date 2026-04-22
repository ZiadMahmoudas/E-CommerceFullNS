// API/Repo/CouponRepo.cs
using API.Database;
using API.Entities.Coupons;
using API.enums;
using API.Repo.interfaceRepo;
using Microsoft.EntityFrameworkCore;

namespace API.Repo
{
    public class CouponRepo : ICouponRepo
    {
        private readonly DataContext _context;

        public CouponRepo(DataContext context)
        {
            _context = context;
        }

        public async Task<Coupon?> GetCouponByIdAsync(int id)
        {
            return await _context.Coupons
                .Include(c => c.CouponUsages)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Coupon?> GetCouponByCodeAsync(string code)
        {
            return await _context.Coupons
                .Include(c => c.CouponUsages)
                .FirstOrDefaultAsync(c => c.Code.ToLower() == code.ToLower());
        }

        public async Task<List<Coupon>> GetAllCouponsAsync()
        {
            return await _context.Coupons
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<Coupon>> GetActiveCouponsAsync()
        {
            var now = DateTime.UtcNow;
            return await _context.Coupons
                .Where(c => c.Status == CouponStatus.Active 
                         && c.StartDate <= now 
                         && (c.EndDate == null || c.EndDate >= now))
                .ToListAsync();
        }

        public async Task<Coupon> CreateCouponAsync(Coupon coupon)
        {
            _context.Coupons.Add(coupon);
            await _context.SaveChangesAsync();
            return coupon;
        }

        public async Task UpdateCouponAsync(Coupon coupon)
        {
            coupon.UpdatedAt = DateTime.UtcNow;
            _context.Coupons.Update(coupon);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteCouponAsync(int id)
        {
            var coupon = await _context.Coupons.FindAsync(id);
            if (coupon != null)
            {
                _context.Coupons.Remove(coupon);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> CouponExistsAsync(string code)
        {
            return await _context.Coupons
                .AnyAsync(c => c.Code.ToLower() == code.ToLower());
        }

        public async Task AddCouponUsageAsync(CouponUsage usage)
        {
            _context.CouponUsages.Add(usage);
            await _context.SaveChangesAsync();
        }

        public async Task<int> GetCouponUsageCountAsync(int couponId, string userId)
        {
            return await _context.CouponUsages
                .CountAsync(u => u.CouponId == couponId && u.UserId == userId);
        }
    }
}