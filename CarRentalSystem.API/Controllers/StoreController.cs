using CarRentalSystem.Core.Common;
using CarRentalSystem.Core.DTOs;
using CarRentalSystem.Core.Entities;
using CarRentalSystem.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarRentalSystem.API.Controllers;

[ApiController]
[Route("api/stores")]
public class StoreController : ControllerBase
{
    private readonly CarRentalDbContext _context;

    public StoreController(CarRentalDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<Store>>> CreateStore([FromBody] StoreDTO dto)
    {
        var store = new Store { StoreName = dto.StoreName, Address = dto.Address, Phone = dto.Phone, Status = dto.Status };
        _context.Stores.Add(store);
        await _context.SaveChangesAsync();
        return ApiResponse<Store>.Success(store);
    }

    [HttpPut("{storeId:long}")]
    public async Task<ActionResult<ApiResponse<Store>>> UpdateStore(long storeId, [FromBody] StoreDTO dto)
    {
        var store = await _context.Stores.FindAsync(storeId);
        if (store == null) return ApiResponse<Store>.Fail(404, "门店不存在");
        store.StoreName = dto.StoreName; store.Address = dto.Address;
        store.Phone = dto.Phone; store.Status = dto.Status;
        await _context.SaveChangesAsync();
        return ApiResponse<Store>.Success(store);
    }

    [HttpGet("{storeId:long}")]
    public async Task<ActionResult<ApiResponse<Store>>> GetStore(long storeId)
    {
        var store = await _context.Stores.FindAsync(storeId);
        if (store == null) return ApiResponse<Store>.Fail(404, "门店不存在");
        return ApiResponse<Store>.Success(store);
    }

    [HttpGet("active")]
    public async Task<ActionResult<ApiResponse<List<Store>>>> GetActiveStores()
    {
        var stores = await _context.Stores.Where(s => s.Status == 1).ToListAsync();
        return ApiResponse<List<Store>>.Success(stores);
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PageResult<Store>>>> PageStores(
        [FromQuery] int pageNum = 1, [FromQuery] int pageSize = 10, [FromQuery] int? status = null)
    {
        pageNum = Math.Max(1, pageNum);
        pageSize = Math.Max(1, pageSize);
        var query = _context.Stores.AsQueryable();
        if (status.HasValue) query = query.Where(s => s.Status == status.Value);
        var total = await query.CountAsync();
        var items = await query.OrderByDescending(s => s.StoreId)
            .Skip((pageNum - 1) * pageSize).Take(pageSize).ToListAsync();
        return ApiResponse<PageResult<Store>>.Success(PageResult<Store>.Of(total, pageNum, pageSize, items));
    }

    [HttpPut("{storeId:long}/toggle-status")]
    public async Task<ActionResult<ApiResponse<object>>> ToggleStoreStatus(long storeId)
    {
        var store = await _context.Stores.FindAsync(storeId);
        if (store == null) return ApiResponse<object>.Fail(404, "门店不存在");
        store.Status = store.Status == 1 ? 0 : 1;
        await _context.SaveChangesAsync();
        return ApiResponse<object>.Success(null!);
    }
}
