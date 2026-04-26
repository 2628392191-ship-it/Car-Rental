namespace CarRentalSystem.Core.Entities;

public class Coupon
{
    public long CouponId { get; set; }
    public string CouponName { get; set; } = string.Empty;
    public int CouponType { get; set; }
    public decimal? DiscountAmount { get; set; }
    public decimal? DiscountRate { get; set; }
    public decimal MinAmount { get; set; }
    public int TotalCount { get; set; }
    public int UsedCount { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int Status { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class UserCoupon
{
    public long UserCouponId { get; set; }
    public long UserId { get; set; }
    public long CouponId { get; set; }
    public long? OrderId { get; set; }
    public int Status { get; set; }
    public DateTime ReceivedAt { get; set; }
    public DateTime? UsedAt { get; set; }
}

public class OrderReview
{
    public long ReviewId { get; set; }
    public long OrderId { get; set; }
    public long UserId { get; set; }
    public long VehicleId { get; set; }
    public int Rating { get; set; }
    public string? Content { get; set; }
    public string? Images { get; set; }
    public string? Reply { get; set; }
    public DateTime? ReplyTime { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class UserFavorite
{
    public long FavoriteId { get; set; }
    public long UserId { get; set; }
    public long VehicleId { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class UserVerification
{
    public long VerificationId { get; set; }
    public long UserId { get; set; }
    public string RealName { get; set; } = string.Empty;
    public string IdCard { get; set; } = string.Empty;
    public string DriverLicense { get; set; } = string.Empty;
    public string? IdCardFront { get; set; }
    public string? IdCardBack { get; set; }
    public string? DriverLicensePhoto { get; set; }
    public int Status { get; set; }
    public string? RejectReason { get; set; }
    public DateTime? VerifiedAt { get; set; }
    public DateTime CreatedAt { get; set; }
}
