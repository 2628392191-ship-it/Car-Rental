namespace CarRentalSystem.Core.Entities;

/// <summary>
/// 门店信息实体
/// </summary>
public class Store
{
    public long StoreId { get; set; }
    public string StoreName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    
    /// <summary>
    /// 状态: 1-正常营业, 0-停业整顿
    /// </summary>
    public int Status { get; set; }
    
    // 导航属性
    public ICollection<BusVehicle> Vehicles { get; set; } = new List<BusVehicle>();
    public ICollection<Admin> Admins { get; set; } = new List<Admin>();
}
