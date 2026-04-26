using CarRentalSystem.Core.Common;
using CarRentalSystem.Core.Constants;
using CarRentalSystem.Core.DTOs;
using CarRentalSystem.Core.Entities;
using CarRentalSystem.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarRentalSystem.API.Controllers;

[ApiController]
[Route("api/vehicles")]
public class VehicleController : ControllerBase
{
    private readonly CarRentalDbContext _context;
    
    public VehicleController(CarRentalDbContext context)
    {
        _context = context;
    }
    
    [HttpPost]
    public async Task<ActionResult<ApiResponse<BusVehicle>>> CreateVehicle([FromBody] BusVehicleDTO dto)
    {
        if (await _context.BusVehicles.AnyAsync(v => v.PlateNumber == dto.PlateNumber))
            return ApiResponse<BusVehicle>.Fail(400, "车牌号已存在");
        if (await _context.BusVehicles.AnyAsync(v => v.Vin == dto.Vin))
            return ApiResponse<BusVehicle>.Fail(400, "车架号已存在");
        if (!await _context.Stores.AnyAsync(s => s.StoreId == dto.CurrentStoreId))
            return ApiResponse<BusVehicle>.Fail(400, "门店不存在");

        var vehicle = new BusVehicle
        {
            PlateNumber = dto.PlateNumber, Vin = dto.Vin, BrandModel = dto.BrandModel,
            CurrentMileage = dto.CurrentMileage, DailyPrice = dto.DailyPrice,
            CurrentStoreId = dto.CurrentStoreId, Status = dto.Status
        };
        _context.BusVehicles.Add(vehicle);
        await _context.SaveChangesAsync();
        return ApiResponse<BusVehicle>.Success(vehicle);
    }

    [HttpPut("{vehicleId:long}")]
    public async Task<ActionResult<ApiResponse<BusVehicle>>> UpdateVehicle(long vehicleId, [FromBody] BusVehicleDTO dto)
    {
        var vehicle = await _context.BusVehicles.FindAsync(vehicleId);
        if (vehicle == null) return ApiResponse<BusVehicle>.Fail(404, "车辆不存在");
        if (await _context.BusVehicles.AnyAsync(v => v.VehicleId != vehicleId && v.PlateNumber == dto.PlateNumber))
            return ApiResponse<BusVehicle>.Fail(400, "车牌号已存在");
        if (await _context.BusVehicles.AnyAsync(v => v.VehicleId != vehicleId && v.Vin == dto.Vin))
            return ApiResponse<BusVehicle>.Fail(400, "车架号已存在");
        if (!await _context.Stores.AnyAsync(s => s.StoreId == dto.CurrentStoreId))
            return ApiResponse<BusVehicle>.Fail(400, "门店不存在");

        vehicle.PlateNumber = dto.PlateNumber; vehicle.Vin = dto.Vin; vehicle.BrandModel = dto.BrandModel;
        vehicle.CurrentMileage = dto.CurrentMileage; vehicle.DailyPrice = dto.DailyPrice;
        vehicle.CurrentStoreId = dto.CurrentStoreId; vehicle.Status = dto.Status;
        await _context.SaveChangesAsync();
        return ApiResponse<BusVehicle>.Success(vehicle);
    }

    /// <summary>分页查询车辆</summary>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PageResult<BusVehicle>>>> PageVehicles(
        [FromQuery] int pageNum = 1, [FromQuery] int pageSize = 10,
        [FromQuery] long? storeId = null, [FromQuery] int? status = null, [FromQuery] string? keyword = null)
    {
        pageNum = Math.Max(1, pageNum);
        pageSize = Math.Max(1, pageSize);
        var query = _context.BusVehicles.AsQueryable();
        if (storeId.HasValue) query = query.Where(v => v.CurrentStoreId == storeId.Value);
        if (status.HasValue) query = query.Where(v => v.Status == status.Value);
        if (!string.IsNullOrWhiteSpace(keyword))
            query = query.Where(v => v.PlateNumber.Contains(keyword) || v.Vin.Contains(keyword) || v.BrandModel.Contains(keyword));

        var total = await query.CountAsync();
        var items = await query.OrderByDescending(v => v.VehicleId)
            .Skip((pageNum - 1) * pageSize).Take(pageSize).ToListAsync();
        return ApiResponse<PageResult<BusVehicle>>.Success(PageResult<BusVehicle>.Of(total, pageNum, pageSize, items));
    }

    [HttpGet("store/{storeId}/available")]
    public async Task<ActionResult<ApiResponse<List<BusVehicle>>>> GetAvailableVehicles(long storeId)
    {
        var vehicles = await _context.BusVehicles
            .Where(v => v.CurrentStoreId == storeId && v.Status == BusVehicleStatus.Available).ToListAsync();
        return ApiResponse<List<BusVehicle>>.Success(vehicles);
    }

    [HttpGet("{vehicleId}")]
    public async Task<ActionResult<ApiResponse<BusVehicle>>> GetVehicle(long vehicleId)
    {
        var vehicle = await _context.BusVehicles.FindAsync(vehicleId);
        if (vehicle == null) return ApiResponse<BusVehicle>.Fail(404, "车辆不存在");
        return ApiResponse<BusVehicle>.Success(vehicle);
    }

    [HttpPut("{vehicleId}/status")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateVehicleStatus(long vehicleId, [FromQuery] int status)
    {
        var vehicle = await _context.BusVehicles.FindAsync(vehicleId);
        if (vehicle == null) return ApiResponse<object>.Fail(404, "车辆不存在");
        vehicle.Status = status;
        await _context.SaveChangesAsync();
        return ApiResponse<object>.Success(null!);
    }

    [HttpPut("{vehicleId:long}/mileage")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateMileage(long vehicleId, [FromQuery] int mileage)
    {
        var vehicle = await _context.BusVehicles.FindAsync(vehicleId);
        if (vehicle == null) return ApiResponse<object>.Fail(404, "车辆不存在");
        if (mileage < vehicle.CurrentMileage) return ApiResponse<object>.Fail(400, "新里程不能小于当前里程");
        vehicle.CurrentMileage = mileage;
        await _context.SaveChangesAsync();
        return ApiResponse<object>.Success(null!);
    }

    [HttpPut("{vehicleId:long}/transfer")]
    public async Task<ActionResult<ApiResponse<object>>> TransferVehicle(long vehicleId, [FromQuery] long targetStoreId)
    {
        var vehicle = await _context.BusVehicles.FindAsync(vehicleId);
        if (vehicle == null) return ApiResponse<object>.Fail(404, "车辆不存在");
        if (vehicle.Status != BusVehicleStatus.Available) return ApiResponse<object>.Fail(400, "只有空闲状态的车辆才能调度");
        if (!await _context.Stores.AnyAsync(s => s.StoreId == targetStoreId)) return ApiResponse<object>.Fail(400, "目标门店不存在");
        vehicle.CurrentStoreId = targetStoreId;
        await _context.SaveChangesAsync();
        return ApiResponse<object>.Success(null!);
    }

    [HttpPut("{vehicleId:long}/scrap")]
    public async Task<ActionResult<ApiResponse<object>>> ScrapVehicle(long vehicleId)
    {
        var vehicle = await _context.BusVehicles.FindAsync(vehicleId);
        if (vehicle == null) return ApiResponse<object>.Fail(404, "车辆不存在");
        if (vehicle.Status == BusVehicleStatus.Rented) return ApiResponse<object>.Fail(400, "租赁中的车辆不能报废");
        vehicle.Status = BusVehicleStatus.Scrapped;
        await _context.SaveChangesAsync();
        return ApiResponse<object>.Success(null!);
    }
}
