namespace WebBanHang.Models;

public class ProductListViewModel
{
    public IEnumerable<Product> Items { get; set; } = [];
    public string? Keyword { get; set; }
    public int? CategoryId { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 8;
    public int TotalItems { get; set; }

    public int TotalPages => (int)Math.Ceiling(TotalItems / (double)PageSize);
}
