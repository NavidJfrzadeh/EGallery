namespace App.Domain.Entities._0.Common;

public class PageResult<T>
{
    public List<T> Items { get; set; } = new();
    public int PageNumber { get; set; }
    public int TotalPages { get; set; }
}
