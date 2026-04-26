using System.ComponentModel.DataAnnotations;

namespace CarRentalSystem.Core.DTOs;

public class StoreDTO
{
    [Required(ErrorMessage = "门店名称不能为空")]
    public string StoreName { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "地址不能为空")]
    public string Address { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "电话不能为空")]
    public string Phone { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "状态不能为空")]
    public int Status { get; set; }
}

public class BusVehicleDTO
{
    [Required(ErrorMessage = "车牌号不能为空")]
    public string PlateNumber { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "车架号不能为空")]
    public string Vin { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "品牌型号不能为空")]
    public string BrandModel { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "当前里程不能为空")]
    [Range(0, int.MaxValue, ErrorMessage = "里程不能为负数")]
    public int CurrentMileage { get; set; }
    
    [Required(ErrorMessage = "日租价格不能为空")]
    [Range(0, double.MaxValue, ErrorMessage = "价格不能为负数")]
    public decimal DailyPrice { get; set; }
    
    [Required(ErrorMessage = "所属门店不能为空")]
    public long CurrentStoreId { get; set; }
    
    [Required(ErrorMessage = "状态不能为空")]
    public int Status { get; set; }
}

public class CustomerDTO
{
    [Required(ErrorMessage = "姓名不能为空")]
    public string Name { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "手机号不能为空")]
    [RegularExpression(@"^1[3-9]\d{9}$", ErrorMessage = "手机号格式不正确")]
    public string Phone { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "身份证号不能为空")]
    [RegularExpression(@"^[1-9]\d{5}(18|19|20)\d{2}(0[1-9]|1[0-2])(0[1-9]|[12]\d|3[01])\d{3}[0-9Xx]$", 
        ErrorMessage = "身份证号格式不正确")]
    public string IdCard { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "驾驶证档案号不能为空")]
    public string DriverLicense { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "状态不能为空")]
    public int Status { get; set; }
}

public class AdminDTO
{
    [Required(ErrorMessage = "用户名不能为空")]
    public string Username { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "密码不能为空")]
    public string Password { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "真实姓名不能为空")]
    public string RealName { get; set; } = string.Empty;
    
    public long? StoreId { get; set; }
    
    [Required(ErrorMessage = "角色不能为空")]
    public string Role { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "状态不能为空")]
    public int Status { get; set; }
}
