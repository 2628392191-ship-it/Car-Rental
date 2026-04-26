using CarRentalSystem.Core.Common;
using CarRentalSystem.Core.Constants;
using CarRentalSystem.Core.DTOs;
using CarRentalSystem.Core.Entities;
using CarRentalSystem.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarRentalSystem.API.Controllers;

[ApiController]
[Route("api/admins")]
public class AdminController : ControllerBase
{
    private readonly CarRentalDbContext _context;

    public AdminController(CarRentalDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<Admin>>> CreateAdmin([FromBody] AdminDTO dto)
    {
        if (await _context.Admins.AnyAsync(a => a.Username == dto.Username))
        {
            return ApiResponse<Admin>.Fail(400, "用户名已存在");
        }

        if (dto.Role != AdminRole.Admin && dto.Role != AdminRole.Manager && dto.Role != AdminRole.Staff)
        {
            return ApiResponse<Admin>.Fail(400, "角色类型不正确");
        }

        if (dto.Role != AdminRole.Admin && dto.StoreId == null)
        {
            return ApiResponse<Admin>.Fail(400, "店长和店员必须指定所属门店");
        }

        if (dto.StoreId.HasValue && !await _context.Stores.AnyAsync(s => s.StoreId == dto.StoreId.Value))
        {
            return ApiResponse<Admin>.Fail(400, "门店不存在");
        }

        var admin = new Admin
        {
            Username = dto.Username,
            Password = dto.Password,
            RealName = dto.RealName,
            StoreId = dto.StoreId,
            Role = dto.Role,
            Status = dto.Status
        };

        _context.Admins.Add(admin);
        await _context.SaveChangesAsync();
        return ApiResponse<Admin>.Success(admin);
    }

    [HttpPut("{adminId:long}")]
    public async Task<ActionResult<ApiResponse<Admin>>> UpdateAdmin(long adminId, [FromBody] AdminDTO dto)
    {
        var admin = await _context.Admins.FindAsync(adminId);
        if (admin == null)
        {
            return ApiResponse<Admin>.Fail(404, "管理员不存在");
        }

        if (await _context.Admins.AnyAsync(a => a.AdminId != adminId && a.Username == dto.Username))
        {
            return ApiResponse<Admin>.Fail(400, "用户名已存在");
        }

        if (dto.Role != AdminRole.Admin && dto.Role != AdminRole.Manager && dto.Role != AdminRole.Staff)
        {
            return ApiResponse<Admin>.Fail(400, "角色类型不正确");
        }

        if (dto.Role != AdminRole.Admin && dto.StoreId == null)
        {
            return ApiResponse<Admin>.Fail(400, "店长和店员必须指定所属门店");
        }

        if (dto.StoreId.HasValue && !await _context.Stores.AnyAsync(s => s.StoreId == dto.StoreId.Value))
        {
            return ApiResponse<Admin>.Fail(400, "门店不存在");
        }

        admin.Username = dto.Username;
        if (!string.IsNullOrWhiteSpace(dto.Password))
        {
            admin.Password = dto.Password;
        }
        admin.RealName = dto.RealName;
        admin.StoreId = dto.StoreId;
        admin.Role = dto.Role;
        admin.Status = dto.Status;

        await _context.SaveChangesAsync();
        return ApiResponse<Admin>.Success(admin);
    }

    [HttpGet("{adminId:long}")]
    public async Task<ActionResult<ApiResponse<Admin>>> GetAdmin(long adminId)
    {
        var admin = await _context.Admins.FindAsync(adminId);
        if (admin == null)
        {
            return ApiResponse<Admin>.Fail(404, "管理员不存在");
        }

        return ApiResponse<Admin>.Success(admin);
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PageResult<Admin>>>> PageAdmins(
        [FromQuery] int pageNum = 1, [FromQuery] int pageSize = 10,
        [FromQuery] long? storeId = null, [FromQuery] string? role = null, [FromQuery] int? status = null)
    {
        pageNum = Math.Max(1, pageNum);
        pageSize = Math.Max(1, pageSize);
        var query = _context.Admins.AsQueryable();
        if (storeId.HasValue) query = query.Where(a => a.StoreId == storeId.Value);
        if (!string.IsNullOrWhiteSpace(role)) query = query.Where(a => a.Role == role);
        if (status.HasValue) query = query.Where(a => a.Status == status.Value);

        var total = await query.CountAsync();
        var items = await query.OrderByDescending(a => a.AdminId)
            .Skip((pageNum - 1) * pageSize).Take(pageSize).ToListAsync();
        return ApiResponse<PageResult<Admin>>.Success(PageResult<Admin>.Of(total, pageNum, pageSize, items));
    }

    [HttpGet("store/{storeId:long}")]
    public async Task<ActionResult<ApiResponse<List<Admin>>>> ListStoreAdmins(long storeId)
    {
        var admins = await _context.Admins
            .Where(a => a.StoreId == storeId && a.Status == 1)
            .OrderByDescending(a => a.AdminId)
            .ToListAsync();
        return ApiResponse<List<Admin>>.Success(admins);
    }

    [HttpPut("{adminId:long}/toggle-status")]
    public async Task<ActionResult<ApiResponse<object>>> ToggleAdminStatus(long adminId)
    {
        var admin = await _context.Admins.FindAsync(adminId);
        if (admin == null)
        {
            return ApiResponse<object>.Fail(404, "管理员不存在");
        }

        admin.Status = admin.Status == 1 ? 0 : 1;
        await _context.SaveChangesAsync();
        return ApiResponse<object>.Success(null!);
    }
}
