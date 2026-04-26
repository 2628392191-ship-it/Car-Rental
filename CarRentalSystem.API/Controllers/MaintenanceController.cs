using CarRentalSystem.Core.Common;
using CarRentalSystem.Core.Constants;
using CarRentalSystem.Core.DTOs;
using CarRentalSystem.Core.Entities;
using CarRentalSystem.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarRentalSystem.API.Controllers;

[ApiController]
[Route("api/maintenances")]
public class MaintenanceController : ControllerBase
{
    private readonly CarRentalDbContext _context;

    public MaintenanceController(CarRentalDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<Maintenance>>> StartMaintenance([FromBody] MaintenanceDTO dto)
    {
        var vehicle = await _context.BusVehicles.FindAsync(dto.VehicleId);
        if (vehicle == null)
        {
            return ApiResponse<Maintenance>.Fail(404, "车辆不存在");
        }

        if (vehicle.Status == BusVehicleStatus.Rented)
        {
            return ApiResponse<Maintenance>.Fail(400, "租赁中的车辆不能进行维保");
        }

        if (vehicle.Status == BusVehicleStatus.Maintenance)
        {
            return ApiResponse<Maintenance>.Fail(400, "车辆已在维保中");
        }

        if (await _context.Admins.FindAsync(dto.HandlerAdminId) == null)
        {
            return ApiResponse<Maintenance>.Fail(400, "经办人不存在");
        }

        var maintenance = new Maintenance
        {
            VehicleId = dto.VehicleId,
            Type = dto.Type,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            Cost = dto.Cost ?? 0m,
            HandlerAdminId = dto.HandlerAdminId
        };

        _context.Maintenances.Add(maintenance);
        vehicle.Status = BusVehicleStatus.Maintenance;
        await _context.SaveChangesAsync();

        return ApiResponse<Maintenance>.Success(maintenance);
    }

    [HttpPut("{recordId:long}/complete")]
    public async Task<ActionResult<ApiResponse<Maintenance>>> CompleteMaintenance(
        long recordId,
        [FromQuery] DateTime endDate,
        [FromQuery] decimal cost)
    {
        var maintenance = await _context.Maintenances.FindAsync(recordId);
        if (maintenance == null)
        {
            return ApiResponse<Maintenance>.Fail(404, "维保记录不存在");
        }

        if (maintenance.EndDate.HasValue)
        {
            return ApiResponse<Maintenance>.Fail(400, "维保已完成");
        }

        maintenance.EndDate = endDate;
        maintenance.Cost = cost;

        var vehicle = await _context.BusVehicles.FindAsync(maintenance.VehicleId);
        if (vehicle != null)
        {
            vehicle.Status = BusVehicleStatus.Available;
        }

        await _context.SaveChangesAsync();
        return ApiResponse<Maintenance>.Success(maintenance);
    }

    [HttpGet("{recordId:long}")]
    public async Task<ActionResult<ApiResponse<Maintenance>>> GetMaintenance(long recordId)
    {
        var maintenance = await _context.Maintenances.FindAsync(recordId);
        if (maintenance == null)
        {
            return ApiResponse<Maintenance>.Fail(404, "维保记录不存在");
        }

        return ApiResponse<Maintenance>.Success(maintenance);
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PageResult<Maintenance>>>> PageMaintenances(
        [FromQuery] int pageNum = 1, [FromQuery] int pageSize = 10,
        [FromQuery] long? vehicleId = null, [FromQuery] int? type = null, [FromQuery] bool? completed = null)
    {
        pageNum = Math.Max(1, pageNum);
        pageSize = Math.Max(1, pageSize);
        var query = _context.Maintenances.AsQueryable();
        if (vehicleId.HasValue) query = query.Where(m => m.VehicleId == vehicleId.Value);
        if (type.HasValue) query = query.Where(m => m.Type == type.Value);
        if (completed.HasValue)
            query = completed.Value ? query.Where(m => m.EndDate != null) : query.Where(m => m.EndDate == null);

        var total = await query.CountAsync();
        var items = await query.OrderByDescending(m => m.StartDate)
            .Skip((pageNum - 1) * pageSize).Take(pageSize).ToListAsync();
        return ApiResponse<PageResult<Maintenance>>.Success(PageResult<Maintenance>.Of(total, pageNum, pageSize, items));
    }

    [HttpGet("vehicle/{vehicleId:long}")]
    public async Task<ActionResult<ApiResponse<List<Maintenance>>>> GetVehicleMaintenanceHistory(long vehicleId)
    {
        var list = await _context.Maintenances
            .Where(m => m.VehicleId == vehicleId)
            .OrderByDescending(m => m.StartDate)
            .ToListAsync();
        return ApiResponse<List<Maintenance>>.Success(list);
    }

    [HttpGet("ongoing")]
    public async Task<ActionResult<ApiResponse<List<Maintenance>>>> ListOngoingMaintenances()
    {
        var list = await _context.Maintenances
            .Where(m => m.EndDate == null)
            .OrderByDescending(m => m.StartDate)
            .ToListAsync();
        return ApiResponse<List<Maintenance>>.Success(list);
    }

    [HttpGet("vehicle/{vehicleId:long}/total-cost")]
    public async Task<ActionResult<ApiResponse<decimal>>> CalculateTotalMaintenanceCost(long vehicleId)
    {
        var totalCost = await _context.Maintenances
            .Where(m => m.VehicleId == vehicleId && m.EndDate != null)
            .SumAsync(m => m.Cost);
        return ApiResponse<decimal>.Success(totalCost);
    }
}
