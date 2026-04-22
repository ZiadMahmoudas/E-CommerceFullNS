using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using API.Entities.Coupons;

namespace API.Repo.interfaceRepo
{
    public interface ICouponRepo
    {
          Task<Coupon?> GetCouponByIdAsync(int id);
        Task<Coupon?> GetCouponByCodeAsync(string code);
        Task<List<Coupon>> GetAllCouponsAsync();
        Task<List<Coupon>> GetActiveCouponsAsync();
        Task<Coupon> CreateCouponAsync(Coupon coupon);
        Task UpdateCouponAsync(Coupon coupon);
        Task DeleteCouponAsync(int id);
        Task<bool> CouponExistsAsync(string code);
        Task AddCouponUsageAsync(CouponUsage usage);
        Task<int> GetCouponUsageCountAsync(int couponId, string userId);
    }
}