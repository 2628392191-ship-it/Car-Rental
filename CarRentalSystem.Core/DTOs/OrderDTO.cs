using System.ComponentModel.DataAnnotations;

namespace CarRentalSystem.Core.DTOs;

public class BusOrderDTO
{
    [Required(ErrorMessage = "客户ID不能为空")]
    public long CustomerId { get; set; }
    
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
}

public class ReturnVehicleDTO
{
    [Required(ErrorMessage = "订单ID不能为空")]
    public long OrderId { get; set; }
    
    [Required(ErrorMessage = "实际还车门店不能为空")]
    public long RealReturnStoreId { get; set; }
    
    [Required(ErrorMessage = "实际还车时间不能为空")]
    public DateTime RealReturnDate { get; set; }
    
    [Required(ErrorMessage = "当前里程不能为空")]
    public int CurrentMileage { get; set; }
    
    public decimal? ExtraFee { get; set; }
    public string? Remark { get; set; }
}

public class MaintenanceDTO
{
    [Required(ErrorMessage = "车辆ID不能为空")]
    public long VehicleId { get; set; }
    
    [Required(ErrorMessage = "维保类型不能为空")]
    public int Type { get; set; }
    
    [Required(ErrorMessage = "开始时间不能为空")]
    public DateTime StartDate { get; set; }
    
    public DateTime? EndDate { get; set; }
    public decimal? Cost { get; set; }
    
    [Required(ErrorMessage = "经办人不能为空")]
    public long HandlerAdminId { get; set; }
}
