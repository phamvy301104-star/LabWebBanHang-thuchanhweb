using System.ComponentModel.DataAnnotations;

namespace WebBanHang.Models;

public class Category : IAuditable
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên danh mục")]
    [StringLength(50)]
    [Display(Name = "Tên danh mục")]
    public string Name { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public List<Product> Products { get; set; } = [];
}
