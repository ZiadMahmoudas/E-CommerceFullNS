using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using API.DTOS.CouponsDTo;

namespace API.services.interfaceService
{
    public interface ICouponService
    {
        Task<(bool success, string message, CouponValidationResultDto? data)> ValidateCouponAsync(
     string userId, ValidateCouponDto dto);

        Task<(bool success, string message, CouponDto? data)> CreateCouponAsync(CreateCouponDto dto);

        Task<(bool success, string message)> UpdateCouponAsync(int id, UpdateCouponDto dto);

        Task<(bool success, string message, List<CouponDto> data)> GetAllCouponsAsync();

        Task<(bool success, string message, CouponDto? data)> GetCouponByIdAsync(int id);

        Task<(bool success, string message, CouponDto? data)> GetCouponByCodeAsync(string code);

        Task<(bool success, string message)> DeleteCouponAsync(int id);
    }
}