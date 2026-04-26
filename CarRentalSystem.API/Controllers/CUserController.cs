using CarRentalSystem.Core.Common;
using CarRentalSystem.Core.DTOs;
using CarRentalSystem.Core.Entities;
using CarRentalSystem.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarRentalSystem.API.Controllers;

[ApiController]
[Route("api/c/users")]
public class CUserController : ControllerBase
{
    private readonly CarRentalDbContext _context;

    public CUserController(CarRentalDbContext context)
    {
        _context = context;
    }

    [HttpPost("register")]
    public async Task<ActionResult<ApiResponse<CUser>>> Register([FromBody] CUserRegisterDTO dto)
    {
        if (await _context.CUsers.AnyAsync(x => x.Phone == dto.Phone))
        {
            return ApiResponse<CUser>.Fail(400, "手机号已注册");
        }

        var user = new CUser
        {
            Phone = dto.Phone,
            Password = dto.Password,
            Nickname = string.IsNullOrWhiteSpace(dto.Nickname) ? $"用户{dto.Phone[^4..]}" : dto.Nickname,
            IsVerified = 0,
            Status = 1,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        };

        _context.CUsers.Add(user);
        await _context.SaveChangesAsync();
        return ApiResponse<CUser>.Success(user);
    }

    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<CUser>>> Login([FromBody] CUserLoginDTO dto)
    {
        var user = await _context.CUsers.FirstOrDefaultAsync(x => x.Phone == dto.Phone);
        if (user == null)
        {
            return ApiResponse<CUser>.Fail(404, "用户不存在");
        }

        if (user.Password != dto.Password)
        {
            return ApiResponse<CUser>.Fail(400, "密码错误");
        }

        if (user.Status == 0)
        {
            return ApiResponse<CUser>.Fail(400, "账号已被禁用");
        }

        return ApiResponse<CUser>.Success(user);
    }

    [HttpGet("{userId:long}")]
    public async Task<ActionResult<ApiResponse<CUser>>> GetUserInfo(long userId)
    {
        var user = await _context.CUsers.FindAsync(userId);
        if (user == null)
        {
            return ApiResponse<CUser>.Fail(404, "用户不存在");
        }

        return ApiResponse<CUser>.Success(user);
    }

    [HttpPut("{userId:long}")]
    public async Task<ActionResult<ApiResponse<CUser>>> UpdateUserInfo(
        long userId,
        [FromQuery] string? nickname,
        [FromQuery] string? avatar)
    {
        var user = await _context.CUsers.FindAsync(userId);
        if (user == null)
        {
            return ApiResponse<CUser>.Fail(404, "用户不存在");
        }

        if (!string.IsNullOrWhiteSpace(nickname))
        {
            user.Nickname = nickname;
        }

        if (!string.IsNullOrWhiteSpace(avatar))
        {
            user.Avatar = avatar;
        }

        user.UpdatedAt = DateTime.Now;
        await _context.SaveChangesAsync();
        return ApiResponse<CUser>.Success(user);
    }

    [HttpPut("{userId:long}/password")]
    public async Task<ActionResult<ApiResponse<object>>> ChangePassword(
        long userId,
        [FromQuery] string oldPassword,
        [FromQuery] string newPassword)
    {
        var user = await _context.CUsers.FindAsync(userId);
        if (user == null)
        {
            return ApiResponse<object>.Fail(404, "用户不存在");
        }

        if (user.Password != oldPassword)
        {
            return ApiResponse<object>.Fail(400, "原密码错误");
        }

        user.Password = newPassword;
        user.UpdatedAt = DateTime.Now;
        await _context.SaveChangesAsync();
        return ApiResponse<object>.Success(null!);
    }
}
