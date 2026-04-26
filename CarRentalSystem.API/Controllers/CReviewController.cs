using CarRentalSystem.Core.Common;
using CarRentalSystem.Core.DTOs;
using CarRentalSystem.Core.Entities;
using CarRentalSystem.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarRentalSystem.API.Controllers;

[ApiController]
[Route("api/c/reviews")]
public class CReviewController : ControllerBase
{
    private readonly CarRentalDbContext _context;

    public CReviewController(CarRentalDbContext context)
    {
        _context = context;
    }

    [HttpPost("{userId:long}")]
    public async Task<ActionResult<ApiResponse<OrderReview>>> CreateReview(long userId, [FromBody] OrderReviewDTO dto)
    {
        var order = await _context.COrders.FindAsync(dto.OrderId);
        if (order == null)
        {
            return ApiResponse<OrderReview>.Fail(404, "订单不存在");
        }

        if (order.UserId != userId)
        {
            return ApiResponse<OrderReview>.Fail(403, "无权评价此订单");
        }

        if (order.Status != 3)
        {
            return ApiResponse<OrderReview>.Fail(400, "订单状态不允许评价");
        }

        if (await _context.OrderReviews.AnyAsync(x => x.OrderId == dto.OrderId))
        {
            return ApiResponse<OrderReview>.Fail(400, "订单已评价");
        }

        var review = new OrderReview
        {
            OrderId = dto.OrderId,
            UserId = userId,
            VehicleId = order.VehicleId,
            Rating = dto.Rating,
            Content = dto.Content,
            Images = dto.Images,
            CreatedAt = DateTime.Now
        };

        _context.OrderReviews.Add(review);
        order.Status = 4;
        order.UpdatedAt = DateTime.Now;
        await _context.SaveChangesAsync();

        return ApiResponse<OrderReview>.Success(review);
    }

    [HttpPut("{reviewId:long}/reply")]
    public async Task<ActionResult<ApiResponse<OrderReview>>> ReplyReview(long reviewId, [FromQuery] string reply)
    {
        var review = await _context.OrderReviews.FindAsync(reviewId);
        if (review == null)
        {
            return ApiResponse<OrderReview>.Fail(404, "评价不存在");
        }

        review.Reply = reply;
        review.ReplyTime = DateTime.Now;
        await _context.SaveChangesAsync();
        return ApiResponse<OrderReview>.Success(review);
    }

    [HttpGet("vehicle/{vehicleId:long}")]
    public async Task<ActionResult<ApiResponse<object>>> GetVehicleReviews(
        long vehicleId,
        [FromQuery] int pageNum = 1,
        [FromQuery] int pageSize = 10)
    {
        if (pageNum < 1)
        {
            pageNum = 1;
        }

        if (pageSize < 1)
        {
            pageSize = 10;
        }

        var query = _context.OrderReviews.Where(x => x.VehicleId == vehicleId);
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

    [HttpGet("user/{userId:long}")]
    public async Task<ActionResult<ApiResponse<List<OrderReview>>>> GetUserReviews(long userId)
    {
        var list = await _context.OrderReviews
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();
        return ApiResponse<List<OrderReview>>.Success(list);
    }

    [HttpGet("vehicle/{vehicleId:long}/rating")]
    public async Task<ActionResult<ApiResponse<double>>> GetVehicleAverageRating(long vehicleId)
    {
        var list = await _context.OrderReviews
            .Where(x => x.VehicleId == vehicleId)
            .Select(x => x.Rating)
            .ToListAsync();

        var rating = list.Count == 0 ? 0.0 : list.Average();
        return ApiResponse<double>.Success(rating);
    }
}
