using CarRentalSystem.Core.Common;
using CarRentalSystem.Core.Entities;
using CarRentalSystem.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarRentalSystem.API.Controllers;

[ApiController]
[Route("api/c/coupons")]
public class CCouponController : ControllerBase
{
    private readonly CarRentalDbContext _context;

    public CCouponController(CarRentalDbContext context)
    {
        _context = context;
    }

    [HttpGet("available")]
    public async Task<ActionResult<ApiResponse<List<Coupon>>>> GetAvailableCoupons()
    {
        var now = DateTime.Now;
        var coupons = await _context.Coupons
            .Where(x => x.Status == 1 && x.StartDate <= now && x.EndDate >= now && x.TotalCount > x.UsedCount)
            .ToListAsync();
        return ApiResponse<List<Coupon>>.Success(coupons);
    }

    [HttpPost("{userId:long}/receive/{couponId:long}")]
    public async Task<ActionResult<ApiResponse<UserCoupon>>> ReceiveCoupon(long userId, long couponId)
    {
        var coupon = await _context.Coupons.FindAsync(couponId);
        if (coupon == null)
        {
            return ApiResponse<UserCoupon>.Fail(404, "优惠券不存在");
        }

        if (coupon.Status != 1 || DateTime.Now < coupon.StartDate || DateTime.Now > coupon.EndDate)
        {
            return ApiResponse<UserCoupon>.Fail(400, "优惠券已失效");
        }

        if (coupon.UsedCount >= coupon.TotalCount)
        {
            return ApiResponse<UserCoupon>.Fail(400, "优惠券已被领完");
        }

        if (await _context.UserCoupons.AnyAsync(x => x.UserId == userId && x.CouponId == couponId))
        {
            return ApiResponse<UserCoupon>.Fail(400, "您已领取过该优惠券");
        }

        var userCoupon = new UserCoupon
        {
            UserId = userId,
            CouponId = couponId,
            Status = 0,
            ReceivedAt = DateTime.Now
        };

        _context.UserCoupons.Add(userCoupon);
        coupon.UsedCount += 1;
        await _context.SaveChangesAsync();

        return ApiResponse<UserCoupon>.Success(userCoupon);
    }

    [HttpGet("{userId:long}")]
    public async Task<ActionResult<ApiResponse<List<UserCoupon>>>> GetUserCoupons(long userId, [FromQuery] int? status = null)
    {
        var query = _context.UserCoupons.Where(x => x.UserId == userId);
        if (status.HasValue)
        {
            query = query.Where(x => x.Status == status.Value);
        }

        var list = await query
            .OrderByDescending(x => x.ReceivedAt)
            .ToListAsync();

        return ApiResponse<List<UserCoupon>>.Success(list);
    }
}
