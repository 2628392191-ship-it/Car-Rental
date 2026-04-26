using System.Text.Json.Serialization;

namespace CarRentalSystem.Core.Entities;

/// <summary>
/// 车辆资产实体
/// </summary>
public class BusVehicle
{
    public long VehicleId { get; set; }
    public string PlateNumber { get; set; } = string.Empty;
    public string Vin { get; set; } = string.Empty;
    public string BrandModel { get; set; } = string.Empty;
    public int CurrentMileage { get; set; }
    public decimal DailyPrice { get; set; }
    public long CurrentStoreId { get; set; }
    
    /// <summary>
    /// 状态: 0-空闲, 1-租赁中, 2-维保中, 3-报废
    /// </summary>
    public int Status { get; set; }
    
    // 导航属性
    [JsonIgnore] public Store CurrentStore { get; set; } = null!;
    [JsonIgnore] public ICollection<BusOrder> Orders { get; set; } = new List<BusOrder>();
    [JsonIgnore] public ICollection<Maintenance> MaintenanceRecords { get; set; } = new List<Maintenance>();
}
