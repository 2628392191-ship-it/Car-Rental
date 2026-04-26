using CarRentalSystem.Core.Common;
using CarRentalSystem.Core.Constants;
using CarRentalSystem.Core.DTOs;
using CarRentalSystem.Core.Entities;
using CarRentalSystem.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarRentalSystem.API.Controllers;

[ApiController]
[Route("api/customers")]
public class CustomerController : ControllerBase
{
    private readonly CarRentalDbContext _context;

    public CustomerController(CarRentalDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<Customer>>> CreateCustomer([FromBody] CustomerDTO dto)
    {
        if (await _context.Customers.AnyAsync(c => c.Phone == dto.Phone))
        {
            return ApiResponse<Customer>.Fail(400, "手机号已注册");
        }

        if (await _context.Customers.AnyAsync(c => c.IdCard == dto.IdCard))
        {
            return ApiResponse<Customer>.Fail(400, "身份证号已注册");
        }

        var customer = new Customer
        {
            Name = dto.Name,
            Phone = dto.Phone,
            IdCard = dto.IdCard,
            DriverLicense = dto.DriverLicense,
            Status = dto.Status
        };

        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();
        return ApiResponse<Customer>.Success(customer);
    }

    [HttpPut("{customerId:long}")]
    public async Task<ActionResult<ApiResponse<Customer>>> UpdateCustomer(long customerId, [FromBody] CustomerDTO dto)
    {
        var customer = await _context.Customers.FindAsync(customerId);
        if (customer == null)
        {
            return ApiResponse<Customer>.Fail(404, "客户不存在");
        }

        if (await _context.Customers.AnyAsync(c => c.CustomerId != customerId && c.Phone == dto.Phone))
        {
            return ApiResponse<Customer>.Fail(400, "手机号已被使用");
        }

        if (await _context.Customers.AnyAsync(c => c.CustomerId != customerId && c.IdCard == dto.IdCard))
        {
            return ApiResponse<Customer>.Fail(400, "身份证号已被使用");
        }

        customer.Name = dto.Name;
        customer.Phone = dto.Phone;
        customer.IdCard = dto.IdCard;
        customer.DriverLicense = dto.DriverLicense;
        customer.Status = dto.Status;

        await _context.SaveChangesAsync();
        return ApiResponse<Customer>.Success(customer);
    }

    [HttpGet("{customerId:long}")]
    public async Task<ActionResult<ApiResponse<Customer>>> GetCustomer(long customerId)
    {
        var customer = await _context.Customers.FindAsync(customerId);
        if (customer == null)
        {
            return ApiResponse<Customer>.Fail(404, "客户不存在");
        }

        return ApiResponse<Customer>.Success(customer);
    }

    [HttpGet("phone/{phone}")]
    public async Task<ActionResult<ApiResponse<Customer>>> GetCustomerByPhone(string phone)
    {
        var customer = await _context.Customers.FirstOrDefaultAsync(c => c.Phone == phone);
        if (customer == null)
        {
            return ApiResponse<Customer>.Fail(404, "客户不存在");
        }

        return ApiResponse<Customer>.Success(customer);
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PageResult<Customer>>>> PageCustomers(
        [FromQuery] int pageNum = 1, [FromQuery] int pageSize = 10,
        [FromQuery] string? keyword = null, [FromQuery] int? status = null)
    {
        pageNum = Math.Max(1, pageNum);
        pageSize = Math.Max(1, pageSize);
        var query = _context.Customers.AsQueryable();
        if (!string.IsNullOrWhiteSpace(keyword))
            query = query.Where(c => c.Name.Contains(keyword) || c.Phone.Contains(keyword) || c.IdCard.Contains(keyword));
        if (status.HasValue) query = query.Where(c => c.Status == status.Value);

        var total = await query.CountAsync();
        var items = await query.OrderByDescending(c => c.CustomerId)
            .Skip((pageNum - 1) * pageSize).Take(pageSize).ToListAsync();
        return ApiResponse<PageResult<Customer>>.Success(PageResult<Customer>.Of(total, pageNum, pageSize, items));
    }

    [HttpPut("{customerId:long}/blacklist")]
    public async Task<ActionResult<ApiResponse<object>>> AddToBlacklist(long customerId, [FromQuery] string reason)
    {
        var customer = await _context.Customers.FindAsync(customerId);
        if (customer == null)
        {
            return ApiResponse<object>.Fail(404, "客户不存在");
        }

        if (customer.Status == CustomerStatus.Blacklist)
        {
            return ApiResponse<object>.Fail(400, "客户已在黑名单中");
        }

        customer.Status = CustomerStatus.Blacklist;
        await _context.SaveChangesAsync();
        return ApiResponse<object>.Success(null!);
    }

    [HttpDelete("{customerId:long}/blacklist")]
    public async Task<ActionResult<ApiResponse<object>>> RemoveFromBlacklist(long customerId)
    {
        var customer = await _context.Customers.FindAsync(customerId);
        if (customer == null)
        {
            return ApiResponse<object>.Fail(404, "客户不存在");
        }

        if (customer.Status != CustomerStatus.Blacklist)
        {
            return ApiResponse<object>.Fail(400, "客户不在黑名单中");
        }

        customer.Status = CustomerStatus.Normal;
        await _context.SaveChangesAsync();
        return ApiResponse<object>.Success(null!);
    }

    [HttpGet("{customerId:long}/can-rent")]
    public async Task<ActionResult<ApiResponse<bool>>> CanRent(long customerId)
    {
        var customer = await _context.Customers.FindAsync(customerId);
        var canRent = customer != null && customer.Status == CustomerStatus.Normal;
        return ApiResponse<bool>.Success(canRent);
    }
}
