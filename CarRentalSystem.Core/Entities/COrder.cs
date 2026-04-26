using System.Text.Json.Serialization;

namespace CarRentalSystem.Core.Entities;

/// <summary>
/// C端订单实体
/// </summary>
public class COrder
{
    public long OrderId { get; set; }
    public string OrderSn { get; set; } = string.Empty;
    public long UserId { get; set; }
    public long? BusOrderId { get; set; }
    public long VehicleId { get; set; }
    public long PickupStoreId { get; set; }
    public long ReturnStoreId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int RentalDays { get; set; }
    public decimal DailyPrice { get; set; }
    public decimal TotalPrice { get; set; }
    public decimal Deposit { get; set; }
    
    /// <summary>
    /// 状态: 0-待支付, 1-已支付待取车, 2-租赁中, 3-待评价, 4-已完成, 5-已取消, 6-已退款
    /// </summary>
    public int Status { get; set; }
    
    public string? PaymentMethod { get; set; }
    public DateTime? PaymentTime { get; set; }
    public string? CancelReason { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    // 导航属性
    [JsonIgnore] public CUser User { get; set; } = null!;
    [JsonIgnore] public BusOrder? BusOrder { get; set; }
}
