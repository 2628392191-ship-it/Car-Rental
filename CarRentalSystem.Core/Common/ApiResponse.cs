namespace CarRentalSystem.Core.Common;

/// <summary>
/// 统一分页响应，字段名与 MyBatis-Plus Page 保持一致，前端直接用 res.records / res.total
/// </summary>
public class PageResult<T>
{
    public long Total { get; set; }
    public int Current { get; set; }
    public int Size { get; set; }
    public List<T> Records { get; set; } = new();

    public static PageResult<T> Of(long total, int pageNum, int pageSize, List<T> records)
    {
        return new PageResult<T>
        {
            Total = total,
            Current = pageNum,
            Size = pageSize,
            Records = records
        };
    }
}

public class ApiResponse<T>
{
    public int Code { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }

    public static ApiResponse<T> Success(T data)
        => new() { Code = 0, Message = "success", Data = data };

    public static ApiResponse<T> Success(string message, T data)
        => new() { Code = 0, Message = message, Data = data };

    public static ApiResponse<T> Fail(int code, string message)
        => new() { Code = code, Message = message, Data = default };
}
