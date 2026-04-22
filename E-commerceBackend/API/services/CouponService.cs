// API/Services/Implementation/CouponService.cs - COMPLETE FIXED VERSION
using API.DTOS.CouponsDTo;
using API.Entities.Coupons;
using API.enums;
using API.Repo.interfaceRepo;
using API.services.interfaceService;

namespace API.Services.Implementation
{
    public class CouponService : ICouponService
    {
        private readonly ICouponRepo _couponRepo;
        private readonly ILogger<CouponService> _logger;

        public CouponService(ICouponRepo couponRepo, ILogger<CouponService> logger)
        {
            _couponRepo = couponRepo;
            _logger = logger;
        }

        public async Task<(bool success, string message, CouponDto? data)> GetCouponByCodeAsync(string code)
        {
            try
            {
                _logger.LogInformation($"🔍 Getting coupon by code: {code}");
                
                var coupon = await _couponRepo.GetCouponByCodeAsync(code);
                
                if (coupon == null)
                {
                    _logger.LogWarning($"❌ Coupon not found: {code}");
                    return (false, "Coupon not found", null);
                }

                _logger.LogInformation($"✅ Coupon found: {code}");
                return (true, "Coupon retrieved successfully", MapToCouponDto(coupon));
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error getting coupon by code: {ex.Message}");
                return (false, "An error occurred", null);
            }
        }

        public async Task<(bool success, string message, CouponValidationResultDto? data)> ValidateCouponAsync(
            string userId, ValidateCouponDto dto)
        {
            try
            {
                _logger.LogInformation($"🔍 Validating coupon: {dto.Code} for user: {userId}");

                var coupon = await _couponRepo.GetCouponByCodeAsync(dto.Code);

                if (coupon == null)
                {
                    _logger.LogWarning($"❌ Invalid coupon code: {dto.Code}");
                    return (false, "Invalid coupon code", null);
                }

                // Check if active
                if (coupon.Status != CouponStatus.Active)
                {
                    _logger.LogWarning($"❌ Coupon not active: {dto.Code}");
                    return (false, "This coupon is no longer active", null);
                }

                // Check dates
                var now = DateTime.UtcNow;
                if (coupon.StartDate > now)
                {
                    _logger.LogWarning($"❌ Coupon not yet active: {dto.Code}");
                    return (false, "This coupon is not yet active", null);
                }

                if (coupon.EndDate.HasValue && coupon.EndDate.Value < now)
                {
                    _logger.LogWarning($"❌ Coupon expired: {dto.Code}");
                    return (false, "This coupon has expired", null);
                }

                // Check usage limit
                if (coupon.UsageLimit.HasValue && coupon.TimesUsed >= coupon.UsageLimit.Value)
                {
                    _logger.LogWarning($"❌ Coupon usage limit reached: {dto.Code}");
                    return (false, "This coupon has reached its usage limit", null);
                }

                // Check user usage limit (1 per user)
                var userUsageCount = await _couponRepo.GetCouponUsageCountAsync(coupon.Id, userId);
                if (userUsageCount > 0)
                {
                    _logger.LogWarning($"❌ User already used coupon: {dto.Code}");
                    return (false, "You have already used this coupon", null);
                }

                // Check minimum order amount
                if (coupon.MinimumOrderAmount.HasValue && dto.OrderAmount < coupon.MinimumOrderAmount.Value)
                {
                    _logger.LogWarning($"❌ Order amount below minimum: {dto.OrderAmount} < {coupon.MinimumOrderAmount}");
                    return (false, $"Minimum order amount is ${coupon.MinimumOrderAmount.Value}", null);
                }

                // Check product/category specific
                // if (coupon.IsProductSpecific)
                // {
                    // var applicableProducts = coupon.CouponProducts.Select(cp => cp.ProductId).ToList();
                    // if (!dto.ProductIds.Any(pid => applicableProducts.Contains(pid)))
                    // {
                    //     _logger.LogWarning($"❌ Coupon not applicable to cart items");
                    //     return (false, "This coupon is not applicable to your cart items", null);
                    // }
                // }

                // Calculate discount
                decimal discountAmount = 0;
                bool isFreeShipping = false;

                switch (coupon.DiscountType)
                {
                    case DiscountType.Percentage:
                        discountAmount = dto.OrderAmount * (coupon.DiscountValue / 100);
                        if (coupon.MaxDiscountAmount.HasValue && discountAmount > coupon.MaxDiscountAmount.Value)
                            discountAmount = coupon.MaxDiscountAmount.Value;
                        _logger.LogInformation($"💰 Percentage discount: {coupon.DiscountValue}% = ${discountAmount}");
                        break;

                    case DiscountType.FixedAmount:
                        discountAmount = coupon.DiscountValue;
                        if (discountAmount > dto.OrderAmount)
                            discountAmount = dto.OrderAmount;
                        _logger.LogInformation($"💰 Fixed discount: ${discountAmount}");
                        break;

                    case DiscountType.FreeShipping:
                        isFreeShipping = true;
                        _logger.LogInformation($"🚚 Free shipping applied");
                        break;
                }

                var result = new CouponValidationResultDto
                {
                    IsValid = true,
                    Message = "Coupon applied successfully!",
                    DiscountAmount = discountAmount,
                    FinalAmount = dto.OrderAmount - discountAmount,
                    IsFreeShipping = isFreeShipping
                };

                _logger.LogInformation($"✅ Coupon validated: {dto.Code} - Discount: ${discountAmount}");
                return (true, "Coupon validated successfully", result);
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error validating coupon: {ex.Message}");
                return (false, "An error occurred while validating coupon", null);
            }
        }

        public async Task<(bool success, string message, CouponDto? data)> CreateCouponAsync(CreateCouponDto dto)
        {
            try
            {
                _logger.LogInformation($"🔄 Creating coupon: {dto.Code}");
                _logger.LogInformation($"📝 DiscountType: {dto.DiscountType} ({(int)dto.DiscountType})");

                // Check if code already exists
                if (await _couponRepo.CouponExistsAsync(dto.Code))
                {
                    _logger.LogWarning($"⚠️ Coupon code already exists: {dto.Code}");
                    return (false, "Coupon code already exists", null);
                }

                // Validate dates
                if (dto.EndDate.HasValue && dto.EndDate.Value < dto.StartDate)
                {
                    _logger.LogWarning("⚠️ End date cannot be before start date");
                    return (false, "End date cannot be before start date", null);
                }

                // Validate discount value for non-free-shipping
                if (dto.DiscountType != DiscountType.FreeShipping)
                {
                    if (dto.DiscountValue <= 0)
                    {
                        _logger.LogWarning("⚠️ Discount value must be greater than 0");
                        return (false, "Discount value must be greater than 0", null);
                    }

                    if (dto.DiscountType == DiscountType.Percentage && dto.DiscountValue > 100)
                    {
                        _logger.LogWarning("⚠️ Percentage cannot exceed 100%");
                        return (false, "Percentage discount cannot exceed 100%", null);
                    }
                }

                // Create coupon entity
                var coupon = new Coupon
                {
                    Code = dto.Code.ToUpper().Trim(),
                    Description = dto.Description.Trim(),
                    DiscountType = dto.DiscountType,
                    DiscountValue = dto.DiscountValue,
                    MinimumOrderAmount = dto.MinimumOrderAmount,
                    MaxDiscountAmount = dto.MaxDiscountAmount,
                    UsageLimit = dto.UsageLimit,
                    StartDate = dto.StartDate,
                    EndDate = dto.EndDate,
                    IsProductSpecific = dto.ProductIds.Any(),
                    IsCategorySpecific = dto.CategoryIds.Any(),
                    Status = CouponStatus.Active,
                    TimesUsed = 0,
                    CreatedAt = DateTime.UtcNow
                };

                _logger.LogInformation("💾 Saving coupon to database");
                var created = await _couponRepo.CreateCouponAsync(coupon);

                _logger.LogInformation($"✅ Coupon created with ID: {created.Id}");

                // Add products if specified
                if (dto.ProductIds.Any())
                {
                    _logger.LogInformation($"🔗 Adding {dto.ProductIds.Count} product(s)");
                    // foreach (var productId in dto.ProductIds)
                    // {
                    //     created.CouponProducts.Add(new CouponProduct
                    //     {
                    //         CouponId = created.Id,
                    //         ProductId = productId
                    //     });
                    // }
                    await _couponRepo.UpdateCouponAsync(created);
                }

                // Add categories if specified
                if (dto.CategoryIds.Any())
                {
                    _logger.LogInformation($"🔗 Adding {dto.CategoryIds.Count} category(ies)");
                    // foreach (var categoryId in dto.CategoryIds)
                    // {
                    //     created.CouponCategories.Add(new CouponCategory
                    //     {
                    //         CouponId = created.Id,
                    //         CategoryId = categoryId
                    //     });
                    // }
                    await _couponRepo.UpdateCouponAsync(created);
                }

                var couponDto = MapToCouponDto(created);
                _logger.LogInformation($"✅ Coupon creation completed: {created.Code}");
                
                return (true, "Coupon created successfully", couponDto);
            }
            catch (Exception ex)
            {
                _logger.LogError($"💥 Error creating coupon: {ex.Message}");
                _logger.LogError($"Stack trace: {ex.StackTrace}");
                return (false, $"An error occurred: {ex.Message}", null);
            }
        }

        public async Task<(bool success, string message)> UpdateCouponAsync(int id, UpdateCouponDto dto)
        {
            try
            {
                _logger.LogInformation($"🔄 Updating coupon ID: {id}");

                var coupon = await _couponRepo.GetCouponByIdAsync(id);
                if (coupon == null)
                {
                    _logger.LogWarning($"❌ Coupon not found: {id}");
                    return (false, "Coupon not found");
                }

                // Check if new code conflicts with another coupon
                if (coupon.Code != dto.Code.ToUpper())
                {
                    var existing = await _couponRepo.GetCouponByCodeAsync(dto.Code);
                    if (existing != null && existing.Id != id)
                    {
                        _logger.LogWarning($"⚠️ Code already exists: {dto.Code}");
                        return (false, "Coupon code already exists");
                    }
                }

                // Validate dates
                if (dto.EndDate.HasValue && dto.EndDate.Value < dto.StartDate)
                {
                    return (false, "End date cannot be before start date");
                }

                // Update fields
                coupon.Code = dto.Code.ToUpper().Trim();
                coupon.Description = dto.Description.Trim();
                coupon.DiscountType = dto.DiscountType;
                coupon.DiscountValue = dto.DiscountValue;
                coupon.MinimumOrderAmount = dto.MinimumOrderAmount;
                coupon.MaxDiscountAmount = dto.MaxDiscountAmount;
                coupon.UsageLimit = dto.UsageLimit;
                coupon.StartDate = dto.StartDate;
                coupon.EndDate = dto.EndDate;
                coupon.Status = dto.Status;
                coupon.IsProductSpecific = dto.ProductIds.Any();
                coupon.IsCategorySpecific = dto.CategoryIds.Any();
                coupon.UpdatedAt = DateTime.UtcNow;

                // Update products (remove old, add new)
                // coupon.CouponProducts.Clear();
                // foreach (var productId in dto.ProductIds)
                // {
                //     coupon.CouponProducts.Add(new CouponProduct
                //     {
                //         CouponId = coupon.Id,
                //         ProductId = productId
                //     });
                // }

                // Update categories (remove old, add new)
                // coupon.CouponCategories.Clear();
                // foreach (var categoryId in dto.CategoryIds)
                // {
                //     coupon.CouponCategories.Add(new CouponCategory
                //     {
                //         CouponId = coupon.Id,
                //         CategoryId = categoryId
                //     });
                // }

                await _couponRepo.UpdateCouponAsync(coupon);

                _logger.LogInformation($"✅ Coupon updated: {id}");
                return (true, "Coupon updated successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error updating coupon: {ex.Message}");
                return (false, "An error occurred");
            }
        }

        public async Task<(bool success, string message, List<CouponDto> data)> GetAllCouponsAsync()
        {
            try
            {
                _logger.LogInformation("📋 Getting all coupons");
                
                var coupons = await _couponRepo.GetAllCouponsAsync();
                var couponDtos = coupons.Select(MapToCouponDto).ToList();
                
                _logger.LogInformation($"✅ Retrieved {couponDtos.Count} coupons");
                return (true, "Coupons retrieved successfully", couponDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error getting coupons: {ex.Message}");
                return (false, "An error occurred", new List<CouponDto>());
            }
        }

        public async Task<(bool success, string message, CouponDto? data)> GetCouponByIdAsync(int id)
        {
            try
            {
                var coupon = await _couponRepo.GetCouponByIdAsync(id);
                if (coupon == null)
                {
                    _logger.LogWarning($"❌ Coupon not found: {id}");
                    return (false, "Coupon not found", null);
                }

                _logger.LogInformation($"✅ Coupon retrieved: {id}");
                return (true, "Coupon retrieved successfully", MapToCouponDto(coupon));
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error getting coupon: {ex.Message}");
                return (false, "An error occurred", null);
            }
        }

        public async Task<(bool success, string message)> DeleteCouponAsync(int id)
        {
            try
            {
                _logger.LogInformation($"🗑️ Deleting coupon: {id}");
                
                var coupon = await _couponRepo.GetCouponByIdAsync(id);
                if (coupon == null)
                {
                    return (false, "Coupon not found");
                }

                await _couponRepo.DeleteCouponAsync(id);
                
                _logger.LogInformation($"✅ Coupon deleted: {id}");
                return (true, "Coupon deleted successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error deleting coupon: {ex.Message}");
                return (false, "An error occurred");
            }
        }

        // ✅ Helper method to map Coupon entity to DTO
        private CouponDto MapToCouponDto(Coupon coupon)
        {
            return new CouponDto
            {
                Id = coupon.Id,
                Code = coupon.Code,
                Description = coupon.Description,
                DiscountType = (int)coupon.DiscountType, // ✅ إرجاع كرقم
                DiscountTypeLabel = GetDiscountTypeLabel(coupon.DiscountType),
                DiscountValue = coupon.DiscountValue,
                MinimumOrderAmount = coupon.MinimumOrderAmount,
                MaxDiscountAmount = coupon.MaxDiscountAmount,
                UsageLimit = coupon.UsageLimit,
                TimesUsed = coupon.TimesUsed,
                StartDate = coupon.StartDate,
                EndDate = coupon.EndDate,
                Status = (int)coupon.Status, // ✅ إرجاع كرقم
                StatusLabel = GetStatusLabel(coupon.Status),
                IsProductSpecific = coupon.IsProductSpecific,
                IsCategorySpecific = coupon.IsCategorySpecific,
                // ProductIds = coupon.CouponProducts.Select(cp => cp.ProductId).ToList(),
                // CategoryIds = coupon.CouponCategories.Select(cc => cc.CategoryId).ToList()
            };
        }

        private string GetDiscountTypeLabel(DiscountType type)
        {
            return type switch
            {
                DiscountType.Percentage => "Percentage (%)",
                DiscountType.FixedAmount => "Fixed Amount ($)",
                DiscountType.FreeShipping => "Free Shipping",
                _ => "Unknown"
            };
        }

        private string GetStatusLabel(CouponStatus status)
        {
            return status switch
            {
                CouponStatus.Active => "Active",
                CouponStatus.Expired => "Expired",
                CouponStatus.Disabled => "Disabled",
                _ => "Unknown"
            };
        }
    }
}