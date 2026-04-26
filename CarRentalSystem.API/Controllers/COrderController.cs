using CarRentalSystem.Core.Common;
using CarRentalSystem.Core.DTOs;
using CarRentalSystem.Core.Entities;
using CarRentalSystem.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarRentalSystem.API.Controllers;

[ApiController]
[Route("api/c/orders")]
public class COrderController : ControllerBase
{
    private readonly CarRentalDbContext _context;

    public COrderController(CarRentalDbContext context)
    {
        _context = context;
    }

    [HttpPost("{userId:long}")]
    public async Task<ActionResult<ApiResponse<COrder>>> CreateOrder(long userId, [FromBody] COrderCreateDTO dto)
    {
        var user = await _context.CUsers.FindAsync(userId);
        if (user == null)
        {
            return ApiResponse<COrder>.Fail(404, "用户不存在");
        }

        if (user.IsVerified == 0)
        {
            return ApiResponse<COrder>.Fail(400, "请先完成实名认证");
        }

        var customer = await _context.Customers.FindAsync(user.CustomerId);
        if (customer == null)
        {
            return ApiResponse<COrder>.Fail(400, "客户档案不存在");
        }

        if (customer.Status == 2)
        {
            return ApiResponse<COrder>.Fail(400, "您已被列入黑名单，无法租车");
        }

        if (dto.EndDate <= dto.StartDate)
        {
            return ApiResponse<COrder>.Fail(400, "结束时间必须晚于开始时间");
        }

        if (dto.StartDate < DateTime.Now.AddHours(1))
        {
            return ApiResponse<COrder>.Fail(400, "起租时间至少需要提前1小时");
        }

        var vehicle = await _context.BusVehicles.FindAsync(dto.VehicleId);
        if (vehicle == null)
        {
            return ApiResponse<COrder>.Fail(404, "车辆不存在");
        }

        if (vehicle.Status != 0)
        {
            return ApiResponse<COrder>.Fail(400, "车辆当前不可租");
        }

        if (vehicle.CurrentStoreId != dto.PickupStoreId)
        {
            return ApiResponse<COrder>.Fail(400, "车辆不在该取车门店");
        }

        var pickupStore = await _context.Stores.FindAsync(dto.PickupStoreId);
        if (pickupStore == null || pickupStore.Status != 1)
        {
            return ApiResponse<COrder>.Fail(400, "取车门店不可用");
        }

        var returnStore = await _context.Stores.FindAsync(dto.ReturnStoreId);
        if (returnStore == null)
        {
            return ApiResponse<COrder>.Fail(400, "还车门店不存在");
        }

        var days = (int)Math.Ceiling((dto.EndDate - dto.StartDate).TotalDays);
        if (days < 1)
        {
            days = 1;
        }

        var totalPrice = vehicle.DailyPrice * days;

        if (dto.UserCouponId.HasValue)
        {
            var userCoupon = await _context.UserCoupons.FindAsync(dto.UserCouponId.Value);
            if (userCoupon == null || userCoupon.UserId != userId || userCoupon.Status != 0)
            {
                return ApiResponse<COrder>.Fail(400, "优惠券不可用");
            }

            var coupon = await _context.Coupons.FindAsync(userCoupon.CouponId);
            if (coupon == null || coupon.Status != 1 || DateTime.Now < coupon.StartDate || DateTime.Now > coupon.EndDate)
            {
                return ApiResponse<COrder>.Fail(400, "优惠券已失效");
            }

            if (totalPrice < coupon.MinAmount)
            {
                return ApiResponse<COrder>.Fail(400, "订单金额不满足优惠券使用条件");
            }

            if (coupon.DiscountAmount.HasValue)
            {
                totalPrice -= coupon.DiscountAmount.Value;
            }
            else if (coupon.DiscountRate.HasValue)
            {
                totalPrice *= coupon.DiscountRate.Value;
            }

            if (totalPrice < 0)
            {
                totalPrice = 0;
            }
        }

        var order = new COrder
        {
            OrderSn = GenerateOrderSn(),
            UserId = userId,
            VehicleId = dto.VehicleId,
            PickupStoreId = dto.PickupStoreId,
            ReturnStoreId = dto.ReturnStoreId,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            RentalDays = days,
            DailyPrice = vehicle.DailyPrice,
            TotalPrice = totalPrice,
            Deposit = decimal.Round(totalPrice * 0.3m, 2),
            Status = 0,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        };

        _context.COrders.Add(order);
        await _context.SaveChangesAsync();

        if (dto.UserCouponId.HasValue)
        {
            var userCoupon = await _context.UserCoupons.FindAsync(dto.UserCouponId.Value);
            if (userCoupon != null)
            {
                userCoupon.Status = 1;
                userCoupon.OrderId = order.OrderId;
                userCoupon.UsedAt = DateTime.Now;
                await _context.SaveChangesAsync();
            }
        }

        return ApiResponse<COrder>.Success(order);
    }

    [HttpPut("{orderId:long}/pay")]
    public async Task<ActionResult<ApiResponse<COrder>>> PayOrder(long orderId, [FromQuery] string paymentMethod)
    {
        var order = await _context.COrders.FindAsync(orderId);
        if (order == null)
        {
            return ApiResponse<COrder>.Fail(404, "订单不存在");
        }

        if (order.Status != 0)
        {
            return ApiResponse<COrder>.Fail(400, "订单状态不正确");
        }

        var user = await _context.CUsers.FindAsync(order.UserId);
        if (user?.CustomerId == null)
        {
            return ApiResponse<COrder>.Fail(400, "客户信息不存在");
        }

        var busOrder = new BusOrder
        {
            OrderSn = order.OrderSn,
            CustomerId = user.CustomerId.Value,
            VehicleId = order.VehicleId,
            PickupStoreId = order.PickupStoreId,
            ReturnStoreId = order.ReturnStoreId,
            StartDate = order.StartDate,
            EndDate = order.EndDate,
            TotalPrice = order.TotalPrice,
            Status = 0
        };

        _context.BusOrders.Add(busOrder);

        var vehicle = await _context.BusVehicles.FindAsync(order.VehicleId);
        if (vehicle != null)
        {
            vehicle.Status = 1;
        }

        await _context.SaveChangesAsync();

        order.BusOrderId = busOrder.OrderId;
        order.Status = 1;
        order.PaymentMethod = paymentMethod;
        order.PaymentTime = DateTime.Now;
        order.UpdatedAt = DateTime.Now;
        await _context.SaveChangesAsync();

        return ApiResponse<COrder>.Success(order);
    }

    [HttpPut("{orderId:long}/cancel")]
    public async Task<ActionResult<ApiResponse<COrder>>> CancelOrder(long orderId, [FromQuery] string reason)
    {
        var order = await _context.COrders.FindAsync(orderId);
        if (order == null)
        {
            return ApiResponse<COrder>.Fail(404, "订单不存在");
        }

        if (order.Status == 0)
        {
            order.Status = 5;
            order.CancelReason = reason;
            order.UpdatedAt = DateTime.Now;
            await _context.SaveChangesAsync();
            return ApiResponse<COrder>.Success(order);
        }

        if (order.Status == 1)
        {
            if (order.BusOrderId.HasValue)
            {
                var busOrder = await _context.BusOrders.FindAsync(order.BusOrderId.Value);
                if (busOrder != null && busOrder.Status == 0)
                {
                    busOrder.Status = 3;
                    busOrder.Remark = reason;
                }
            }

            var vehicle = await _context.BusVehicles.FindAsync(order.VehicleId);
            if (vehicle != null)
            {
                vehicle.Status = 0;
            }

            order.Status = 6;
            order.CancelReason = reason;
            order.UpdatedAt = DateTime.Now;
            await _context.SaveChangesAsync();
            return ApiResponse<COrder>.Success(order);
        }

        return ApiResponse<COrder>.Fail(400, "订单状态不允许取消");
    }

    [HttpGet("{orderId:long}")]
    public async Task<ActionResult<ApiResponse<COrder>>> GetOrder(long orderId)
    {
        var order = await _context.COrders.FindAsync(orderId);
        if (order == null)
        {
            return ApiResponse<COrder>.Fail(404, "订单不存在");
        }

        return ApiResponse<COrder>.Success(order);
    }

    [HttpGet("user/{userId:long}")]
    public async Task<ActionResult<ApiResponse<object>>> GetUserOrders(
        long userId,
        [FromQuery] int pageNum = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] int? status = null)
    {
        if (pageNum < 1)
        {
            pageNum = 1;
        }

        if (pageSize < 1)
        {
            pageSize = 10;
        }

        var query = _context.COrders.Where(x => x.UserId == userId);
        if (status.HasValue)
        {
            query = query.Where(x => x.Status == status.Value);
        }

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(x => x.CreatedAt)
            .Skip((pageNum - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return ApiResponse<object>.Success(new
        {
            Total = total,
            PageNum = pageNum,
            PageSize = pageSize,
            Items = items
        });
    }

    [HttpPut("{orderId:long}/sync")]
    public async Task<ActionResult<ApiResponse<object>>> SyncOrderStatus(long orderId)
    {
        var order = await _context.COrders.FindAsync(orderId);
        if (order == null || !order.BusOrderId.HasValue)
        {
            return ApiResponse<object>.Success(null!);
        }

        var busOrder = await _context.BusOrders.FindAsync(order.BusOrderId.Value);
        if (busOrder == null)
        {
            return ApiResponse<object>.Success(null!);
        }

        if (busOrder.Status == 1 && order.Status == 1)
        {
            order.Status = 2;
        }
        else if (busOrder.Status == 2 && order.Status == 2)
        {
            order.Status = 3;
        }

        order.UpdatedAt = DateTime.Now;
        await _context.SaveChangesAsync();
        return ApiResponse<object>.Success(null!);
    }

    private static string GenerateOrderSn()
    {
        return $"C{DateTime.Now:yyyyMMddHHmmss}{Random.Shared.Next(0, 10000):D4}";
    }
}
