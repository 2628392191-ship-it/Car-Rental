using CarRentalSystem.Core.Common;
using CarRentalSystem.Core.Entities;
using CarRentalSystem.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarRentalSystem.API.Controllers;

[ApiController]
[Route("api/c/favorites")]
public class CFavoriteController : ControllerBase
{
    private readonly CarRentalDbContext _context;

    public CFavoriteController(CarRentalDbContext context)
    {
        _context = context;
    }

    [HttpPost("{userId:long}/vehicle/{vehicleId:long}")]
    public async Task<ActionResult<ApiResponse<UserFavorite>>> AddFavorite(long userId, long vehicleId)
    {
        if (!await _context.BusVehicles.AnyAsync(x => x.VehicleId == vehicleId))
        {
            return ApiResponse<UserFavorite>.Fail(404, "车辆不存在");
        }

        if (await _context.UserFavorites.AnyAsync(x => x.UserId == userId && x.VehicleId == vehicleId))
        {
            return ApiResponse<UserFavorite>.Fail(400, "已收藏该车辆");
        }

        var favorite = new UserFavorite
        {
            UserId = userId,
            VehicleId = vehicleId,
            CreatedAt = DateTime.Now
        };

        _context.UserFavorites.Add(favorite);
        await _context.SaveChangesAsync();
        return ApiResponse<UserFavorite>.Success(favorite);
    }

    [HttpDelete("{userId:long}/vehicle/{vehicleId:long}")]
    public async Task<ActionResult<ApiResponse<object>>> RemoveFavorite(long userId, long vehicleId)
    {
        var favorites = await _context.UserFavorites
            .Where(x => x.UserId == userId && x.VehicleId == vehicleId)
            .ToListAsync();

        if (favorites.Count > 0)
        {
            _context.UserFavorites.RemoveRange(favorites);
            await _context.SaveChangesAsync();
        }

        return ApiResponse<object>.Success(null!);
    }

    [HttpGet("{userId:long}")]
    public async Task<ActionResult<ApiResponse<List<object>>>> GetUserFavorites(long userId)
    {
        var list = await _context.UserFavorites
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.CreatedAt)
            .Join(_context.BusVehicles,
                fav => fav.VehicleId,
                v => v.VehicleId,
                (fav, v) => new
                {
                    fav.FavoriteId,
                    fav.UserId,
                    fav.VehicleId,
                    fav.CreatedAt,
                    v.BrandModel,
                    v.PlateNumber,
                    v.DailyPrice,
                    v.Status
                })
            .ToListAsync();
        return ApiResponse<List<object>>.Success(list.Cast<object>().ToList());
    }

    [HttpGet("{userId:long}/vehicle/{vehicleId:long}/check")]
    public async Task<ActionResult<ApiResponse<bool>>> IsFavorite(long userId, long vehicleId)
    {
        var result = await _context.UserFavorites.AnyAsync(x => x.UserId == userId && x.VehicleId == vehicleId);
        return ApiResponse<bool>.Success(result);
    }
}
