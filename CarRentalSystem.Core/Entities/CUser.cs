namespace CarRentalSystem.Core.Entities;

/// <summary>
/// C端用户实体
/// </summary>
public class CUser
{
    public long UserId { get; set; }
    public string Phone { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? Nickname { get; set; }
    public string? Avatar { get; set; }
    public long? CustomerId { get; set; }
    
    /// <summary>
    /// 是否实名认证: 0-未认证, 1-已认证
    /// </summary>
    public int IsVerified { get; set; }
    
    /// <summary>
    /// 状态: 1-正常, 0-禁用
    /// </summary>
    public int Status { get; set; }
    
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    // 导航属性
    public Customer? Customer { get; set; }
    public ICollection<COrder> Orders { get; set; } = new List<COrder>();
}
