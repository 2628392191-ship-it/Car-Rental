using System.Text.Json.Serialization;

namespace CarRentalSystem.Core.Entities;

/// <summary>
/// 车辆维保记录实体
/// </summary>
public class Maintenance
{
    public long RecordId { get; set; }
    public long VehicleId { get; set; }
    
    /// <summary>
    /// 维保类型: 1-日常保养, 2-故障维修, 3-事故维修
    /// </summary>
    public int Type { get; set; }
    
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public decimal Cost { get; set; }
    public long HandlerAdminId { get; set; }
    
    // 导航属性
    [JsonIgnore] public BusVehicle Vehicle { get; set; } = null!;
    [JsonIgnore] public Admin HandlerAdmin { get; set; } = null!;
}
