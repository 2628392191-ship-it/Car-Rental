namespace CarRentalSystem.Core.Entities;

/// <summary>
/// 员工/管理员实体
/// </summary>
public class Admin
{
    public long AdminId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string RealName { get; set; } = string.Empty;
    public long? StoreId { get; set; }
    
    /// <summary>
    /// 角色: ADMIN-超管, MANAGER-店长, STAFF-店员
    /// </summary>
    public string Role { get; set; } = "STAFF";
    
    /// <summary>
    /// 状态: 1-在职/正常, 0-离职/禁用
    /// </summary>
    public int Status { get; set; }
    
    // 导航属性
    public Store? Store { get; set; }
}
