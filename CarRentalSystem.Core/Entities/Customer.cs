namespace CarRentalSystem.Core.Entities;

/// <summary>
/// 客户档案实体
/// </summary>
public class Customer
{
    public long CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string IdCard { get; set; } = string.Empty;
    public string DriverLicense { get; set; } = string.Empty;
    
    /// <summary>
    /// 状态: 1-正常, 2-黑名单（禁止租车）
    /// </summary>
    public int Status { get; set; }
    
    // 导航属性
    public ICollection<BusOrder> Orders { get; set; } = new List<BusOrder>();
}
