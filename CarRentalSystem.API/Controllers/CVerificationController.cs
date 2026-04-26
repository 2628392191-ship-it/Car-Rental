using CarRentalSystem.Core.Common;
using CarRentalSystem.Core.DTOs;
using CarRentalSystem.Core.Entities;
using CarRentalSystem.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarRentalSystem.API.Controllers;

[ApiController]
[Route("api/c/verification")]
public class CVerificationController : ControllerBase
{
    private readonly CarRentalDbContext _context;

    public CVerificationController(CarRentalDbContext context)
    {
        _context = context;
    }

    [HttpPost("{userId:long}")]
    public async Task<ActionResult<ApiResponse<UserVerification>>> SubmitVerification(long userId, [FromBody] VerificationDTO dto)
    {
        var user = await _context.CUsers.FindAsync(userId);
        if (user == null)
        {
            return ApiResponse<UserVerification>.Fail(404, "用户不存在");
        }

        if (user.IsVerified == 1)
        {
            return ApiResponse<UserVerification>.Fail(400, "您已完成实名认证");
        }

        var hasPending = await _context.UserVerifications
            .AnyAsync(x => x.UserId == userId && x.Status == 0);
        if (hasPending)
        {
            return ApiResponse<UserVerification>.Fail(400, "您有待审核的认证申请，请耐心等待");
        }

        if (await _context.Customers.AnyAsync(x => x.IdCard == dto.IdCard))
        {
            return ApiResponse<UserVerification>.Fail(400, "该身份证号已被使用");
        }

        var verification = new UserVerification
        {
            UserId = userId,
            RealName = dto.RealName,
            IdCard = dto.IdCard,
            DriverLicense = dto.DriverLicense,
            IdCardFront = dto.IdCardFront,
            IdCardBack = dto.IdCardBack,
            DriverLicensePhoto = dto.DriverLicensePhoto,
            Status = 0,
            CreatedAt = DateTime.Now
        };

        _context.UserVerifications.Add(verification);
        await _context.SaveChangesAsync();
        return ApiResponse<UserVerification>.Success(verification);
    }

    [HttpGet("{userId:long}")]
    public async Task<ActionResult<ApiResponse<UserVerification>>> GetUserVerification(long userId)
    {
        var verification = await _context.UserVerifications
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.CreatedAt)
            .FirstOrDefaultAsync();

        if (verification == null)
        {
            return ApiResponse<UserVerification>.Fail(404, "认证记录不存在");
        }

        return ApiResponse<UserVerification>.Success(verification);
    }

    [HttpPut("{verificationId:long}/approve")]
    public async Task<ActionResult<ApiResponse<object>>> ApproveVerification(
        long verificationId,
        [FromQuery] bool approved,
        [FromQuery] string? rejectReason = null)
    {
        var verification = await _context.UserVerifications.FindAsync(verificationId);
        if (verification == null)
        {
            return ApiResponse<object>.Fail(404, "认证记录不存在");
        }

        if (verification.Status != 0)
        {
            return ApiResponse<object>.Fail(400, "该认证已处理");
        }

        var user = await _context.CUsers.FindAsync(verification.UserId);
        if (user == null)
        {
            return ApiResponse<object>.Fail(404, "用户不存在");
        }

        if (approved)
        {
            var customer = new Customer
            {
                Name = verification.RealName,
                Phone = user.Phone,
                IdCard = verification.IdCard,
                DriverLicense = verification.DriverLicense,
                Status = 1
            };
            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();

            verification.Status = 1;
            verification.VerifiedAt = DateTime.Now;
            user.CustomerId = customer.CustomerId;
            user.IsVerified = 1;
            user.UpdatedAt = DateTime.Now;
        }
        else
        {
            verification.Status = 2;
            verification.RejectReason = rejectReason;
        }

        await _context.SaveChangesAsync();
        return ApiResponse<object>.Success(null!);
    }

    [HttpGet("pending")]
    public async Task<ActionResult<ApiResponse<List<UserVerification>>>> GetPendingVerifications()
    {
        var list = await _context.UserVerifications
            .Where(x => x.Status == 0)
            .OrderBy(x => x.CreatedAt)
            .ToListAsync();
        return ApiResponse<List<UserVerification>>.Success(list);
    }
}
