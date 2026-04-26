using System.ComponentModel.DataAnnotations;

namespace CarRentalSystem.Core.DTOs;

public class CUserRegisterDTO
{
    [Required(ErrorMessage = "手机号不能为空")]
    [RegularExpression(@"^1[3-9]\d{9}$", ErrorMessage = "手机号格式不正确")]
    public string Phone { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "密码不能为空")]
    public string Password { get; set; } = string.Empty;
    
    public string? Nickname { get; set; }
    public string? SmsCode { get; set; }
}

public class CUserLoginDTO
{
    [Required(ErrorMessage = "手机号不能为空")]
    public string Phone { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "密码不能为空")]
    public string Password { get; set; } = string.Empty;
}

public class COrderCreateDTO
{
    [Required(ErrorMessage = "车辆ID不能为空")]
    public long VehicleId { get; set; }
    
    [Required(ErrorMessage = "取车门店不能为空")]
    public long PickupStoreId { get; set; }
    
    [Required(ErrorMessage = "还车门店不能为空")]
    public long ReturnStoreId { get; set; }
    
    [Required(ErrorMessage = "起租时间不能为空")]
    public DateTime StartDate { get; set; }
    
    [Required(ErrorMessage = "结束时间不能为空")]
    public DateTime EndDate { get; set; }
    
    public long? UserCouponId { get; set; }
}

public class VerificationDTO
{
    [Required(ErrorMessage = "真实姓名不能为空")]
    public string RealName { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "身份证号不能为空")]
    [RegularExpression(@"^[1-9]\d{5}(18|19|20)\d{2}(0[1-9]|1[0-2])(0[1-9]|[12]\d|3[01])\d{3}[0-9Xx]$", 
        ErrorMessage = "身份证号格式不正确")]
    public string IdCard { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "驾驶证档案号不能为空")]
    public string DriverLicense { get; set; } = string.Empty;
    
    public string? IdCardFront { get; set; }
    public string? IdCardBack { get; set; }
    public string? DriverLicensePhoto { get; set; }
}

public class OrderReviewDTO
{
    [Required(ErrorMessage = "订单ID不能为空")]
    public long OrderId { get; set; }
    
    [Required(ErrorMessage = "评分不能为空")]
    [Range(1, 5, ErrorMessage = "评分范围1-5星")]
    public int Rating { get; set; }
    
    public string? Content { get; set; }
    public string? Images { get; set; }
}
