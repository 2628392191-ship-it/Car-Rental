using CarRentalSystem.Core.Common;
using CarRentalSystem.Core.Constants;
using CarRentalSystem.Core.DTOs;
using CarRentalSystem.Core.Entities;
using CarRentalSystem.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarRentalSystem.API.Controllers;

[ApiController]
[Route("api/orders")]
public class BusOrderController : ControllerBase
{
    private readonly CarRentalDbContext _context;
    private static readonly decimal OvertimeFeePerHour = 50m;
    private static readonly decimal RelocationFee = 200m;

    public BusOrderController(CarRentalDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<BusOrder>>> CreateOrder([FromBody] BusOrderDTO dto)
    {
        if (dto.EndDate <= dto.StartDate)
        {
            return ApiResponse<BusOrder>.Fail(400, "结束时间必须晚于开始时间");
        }

        var customer = await _context.Customers.FindAsync(dto.CustomerId);
        if (customer == null)
        {
            return ApiResponse<BusOrder>.Fail(404, "客户不存在");
        }
        if (customer.Status == CustomerStatus.Blacklist)
        {
            return ApiResponse<BusOrder>.Fail(400, "该客户已被列入黑名单，无法租车");
        }

        var vehicle = await _context.BusVehicles.FindAsync(dto.VehicleId);
        if (vehicle == null)
        {
            return ApiResponse<BusOrder>.Fail(404, "车辆不存在");
        }
        if (vehicle.Status != BusVehicleStatus.Available)
        {
            return ApiResponse<BusOrder>.Fail(400, "车辆当前不可租");
        }

        var pickupStore = await _context.Stores.FindAsync(dto.PickupStoreId);
        if (pickupStore == null)
        {
            return ApiResponse<BusOrder>.Fail(400, "取车门店不存在");
        }
        if (pickupStore.Status != 1)
        {
            return ApiResponse<BusOrder>.Fail(400, "取车门店已停业");
        }

        if (await _context.Stores.FindAsync(dto.ReturnStoreId) == null)
        {
            return ApiResponse<BusOrder>.Fail(400, "还车门店不存在");
        }

        if (vehicle.CurrentStoreId != dto.PickupStoreId)
        {
            return ApiResponse<BusOrder>.Fail(400, "车辆不在该取车门店");
        }

        var days = (long)(dto.EndDate - dto.StartDate).TotalDays;
        if (days < 1)
        {
            days = 1;
        }
        var totalPrice = vehicle.DailyPrice * days;

        var order = new BusOrder
        {
            OrderSn = GenerateOrderSn(),
            CustomerId = dto.CustomerId,
            VehicleId = dto.VehicleId,
            PickupStoreId = dto.PickupStoreId,
            ReturnStoreId = dto.ReturnStoreId,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            TotalPrice = totalPrice,
            Status = BusOrderStatus.PendingPickup
        };

        _context.BusOrders.Add(order);
        vehicle.Status = BusVehicleStatus.Rented;
        await _context.SaveChangesAsync();

        return ApiResponse<BusOrder>.Success(order);
    }

    [HttpPut("{orderId:long}/pickup")]
    public async Task<ActionResult<ApiResponse<BusOrder>>> PickupVehicle(long orderId)
    {
        var order = await _context.BusOrders.FindAsync(orderId);
        if (order == null)
        {
            return ApiResponse<BusOrder>.Fail(404, "订单不存在");
        }

        if (order.Status != BusOrderStatus.PendingPickup)
        {
            return ApiResponse<BusOrder>.Fail(400, "订单状态不正确");
        }

        order.Status = BusOrderStatus.InProgress;
        await _context.SaveChangesAsync();
        return ApiResponse<BusOrder>.Success(order);
    }

    [HttpPut("return")]
    public async Task<ActionResult<ApiResponse<BusOrder>>> ReturnVehicle([FromBody] ReturnVehicleDTO dto)
    {
        var order = await _context.BusOrders.FindAsync(dto.OrderId);
        if (order == null)
        {
            return ApiResponse<BusOrder>.Fail(404, "订单不存在");
        }

        if (order.Status != BusOrderStatus.InProgress)
        {
            return ApiResponse<BusOrder>.Fail(400, "订单状态不正确，无法还车");
        }

        if (await _context.Stores.FindAsync(dto.RealReturnStoreId) == null)
        {
            return ApiResponse<BusOrder>.Fail(400, "还车门店不存在");
        }

        var actualPay = order.TotalPrice;
        var remark = string.Empty;

        if (dto.RealReturnDate > order.EndDate)
        {
            var overtimeHours = (long)(dto.RealReturnDate - order.EndDate).TotalHours;
            if (overtimeHours > 0)
            {
                var overtimeFee = OvertimeFeePerHour * overtimeHours;
                actualPay += overtimeFee;
                remark += $"超时{overtimeHours}小时，加收超时费{overtimeFee}元；";
            }
        }

        if (dto.RealReturnStoreId != order.ReturnStoreId)
        {
            actualPay += RelocationFee;
            remark += $"异地还车，加收调度费{RelocationFee}元；";
        }

        if (dto.ExtraFee.HasValue && dto.ExtraFee.Value > 0)
        {
            actualPay += dto.ExtraFee.Value;
            if (!string.IsNullOrWhiteSpace(dto.Remark))
            {
                remark += dto.Remark;
            }
        }

        order.RealReturnStoreId = dto.RealReturnStoreId;
        order.RealReturnDate = dto.RealReturnDate;
        order.ActualPay = actualPay;
        order.Status = BusOrderStatus.Completed;
        order.Remark = string.IsNullOrWhiteSpace(remark) ? dto.Remark : remark;

        var vehicle = await _context.BusVehicles.FindAsync(order.VehicleId);
        if (vehicle != null)
        {
            vehicle.Status = BusVehicleStatus.Available;
            vehicle.CurrentStoreId = dto.RealReturnStoreId;
            vehicle.CurrentMileage = dto.CurrentMileage;
        }

        await _context.SaveChangesAsync();
        return ApiResponse<BusOrder>.Success(order);
    }

    [HttpPut("{orderId:long}/cancel")]
    public async Task<ActionResult<ApiResponse<BusOrder>>> CancelOrder(long orderId, [FromQuery] string reason)
    {
        var order = await _context.BusOrders.FindAsync(orderId);
        if (order == null)
        {
            return ApiResponse<BusOrder>.Fail(404, "订单不存在");
        }

        if (order.Status == BusOrderStatus.Completed)
        {
            return ApiResponse<BusOrder>.Fail(400, "已完成的订单不能取消");
        }

        if (order.Status == BusOrderStatus.Cancelled)
        {
            return ApiResponse<BusOrder>.Fail(400, "订单已取消");
        }

        if (order.Status == BusOrderStatus.PendingPickup)
        {
            var vehicle = await _context.BusVehicles.FindAsync(order.VehicleId);
            if (vehicle != null)
            {
                vehicle.Status = BusVehicleStatus.Available;
            }
        }

        order.Status = BusOrderStatus.Cancelled;
        order.Remark = reason;
        await _context.SaveChangesAsync();
        return ApiResponse<BusOrder>.Success(order);
    }

    [HttpGet("{orderId:long}")]
    public async Task<ActionResult<ApiResponse<BusOrder>>> GetOrder(long orderId)
    {
        var order = await _context.BusOrders.FindAsync(orderId);
        if (order == null)
        {
            return ApiResponse<BusOrder>.Fail(404, "订单不存在");
        }

        return ApiResponse<BusOrder>.Success(order);
    }

    [HttpGet("sn/{orderSn}")]
    public async Task<ActionResult<ApiResponse<BusOrder>>> GetOrderByOrderSn(string orderSn)
    {
        var order = await _context.BusOrders.FirstOrDefaultAsync(o => o.OrderSn == orderSn);
        if (order == null)
        {
            return ApiResponse<BusOrder>.Fail(404, "订单不存在");
        }

        return ApiResponse<BusOrder>.Success(order);
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PageResult<BusOrder>>>> PageOrders(
        [FromQuery] int pageNum = 1, [FromQuery] int pageSize = 10,
        [FromQuery] long? customerId = null, [FromQuery] long? vehicleId = null,
        [FromQuery] long? storeId = null, [FromQuery] int? status = null,
        [FromQuery] DateTime? startDate = null, [FromQuery] DateTime? endDate = null)
    {
        pageNum = Math.Max(1, pageNum);
        pageSize = Math.Max(1, pageSize);
        var query = _context.BusOrders.AsQueryable();
        if (customerId.HasValue) query = query.Where(o => o.CustomerId == customerId.Value);
        if (vehicleId.HasValue) query = query.Where(o => o.VehicleId == vehicleId.Value);
        if (storeId.HasValue) query = query.Where(o => o.PickupStoreId == storeId.Value || o.ReturnStoreId == storeId.Value);
        if (status.HasValue) query = query.Where(o => o.Status == status.Value);
        if (startDate.HasValue) query = query.Where(o => o.StartDate >= startDate.Value);
        if (endDate.HasValue) query = query.Where(o => o.EndDate <= endDate.Value);

        var total = await query.CountAsync();
        var items = await query.OrderByDescending(o => o.OrderId)
            .Skip((pageNum - 1) * pageSize).Take(pageSize).ToListAsync();
        return ApiResponse<PageResult<BusOrder>>.Success(PageResult<BusOrder>.Of(total, pageNum, pageSize, items));
    }

    [HttpGet("customer/{customerId:long}")]
    public async Task<ActionResult<ApiResponse<List<BusOrder>>>> GetCustomerOrders(long customerId)
    {
        var list = await _context.BusOrders
            .Where(o => o.CustomerId == customerId)
            .OrderByDescending(o => o.StartDate)
            .ToListAsync();
        return ApiResponse<List<BusOrder>>.Success(list);
    }

    [HttpGet("ongoing")]
    public async Task<ActionResult<ApiResponse<List<BusOrder>>>> ListOngoingOrders()
    {
        var list = await _context.BusOrders
            .Where(o => o.Status == BusOrderStatus.InProgress)
            .OrderBy(o => o.EndDate)
            .ToListAsync();
        return ApiResponse<List<BusOrder>>.Success(list);
    }

    [HttpGet("store/{storeId:long}/revenue")]
    public async Task<ActionResult<ApiResponse<decimal>>> CalculateStoreRevenue(
        long storeId,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null)
    {
        var query = _context.BusOrders.Where(o => o.PickupStoreId == storeId && o.Status == BusOrderStatus.Completed);

        if (startDate.HasValue)
        {
            query = query.Where(o => o.StartDate >= startDate.Value);
        }
        if (endDate.HasValue)
        {
            query = query.Where(o => o.EndDate <= endDate.Value);
        }

        var orders = await query.ToListAsync();
        var revenue = orders.Sum(o => o.ActualPay ?? o.TotalPrice);
        return ApiResponse<decimal>.Success(revenue);
    }

    private static string GenerateOrderSn()
    {
        return $"ORD{DateTime.Now:yyyyMMddHHmmss}{Random.Shared.Next(0, 10000):D4}";
    }
}
