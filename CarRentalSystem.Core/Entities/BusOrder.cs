using System.Text.Json.Serialization;

namespace CarRentalSystem.Core.Entities;

/// <summary>
/// B端订单实体
/// </summary>
public class BusOrder
{
    public long OrderId { get; set; }
    public string OrderSn { get; set; } = string.Empty;
    public long CustomerId { get; set; }
    public long VehicleId { get; set; }
    public long PickupStoreId { get; set; }
    public long ReturnStoreId { get; set; }
    public long? RealReturnStoreId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public DateTime? RealReturnDate { get; set; }
    public decimal TotalPrice { get; set; }
    public decimal? ActualPay { get; set; }
    
    /// <summary>
    /// 状态: 0-待取车, 1-租赁中, 2-已完成, 3-已取消
    /// </summary>
    public int Status { get; set; }
    
    public string? Remark { get; set; }
    
    // 导航属性
    [JsonIgnore] public Customer Customer { get; set; } = null!;
    [JsonIgnore] public BusVehicle Vehicle { get; set; } = null!;
    [JsonIgnore] public Store PickupStore { get; set; } = null!;
    [JsonIgnore] public Store ReturnStore { get; set; } = null!;
}
