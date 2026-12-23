using System.ComponentModel.DataAnnotations;
using WebBanHang.Validation;

namespace WebBanHang.Models;

public class ProductFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm")]
    [StringLength(100, ErrorMessage = "Tên tối đa 100 ký tự")]
    [Display(Name = "Tên sản phẩm")]
    public string Name { get; set; } = string.Empty;

    [Range(1000, 1_000_000_000, ErrorMessage = "Giá từ 1.000 đến 1.000.000.000")]
    [Display(Name = "Giá")]
    public decimal Price { get; set; }

    [Display(Name = "Mô tả")]
    public string? Description { get; set; }

    [Display(Name = "Danh mục")]
    public int CategoryId { get; set; }

    public string? ImageUrl { get; set; }

    [Display(Name = "Ảnh đại diện")]
    [AllowedExtensions(".jpg", ".jpeg", ".png", ".webp")]
    [MaxFileSize(2 * 1024 * 1024)]
    public IFormFile? ImageFile { get; set; }

    [Display(Name = "Ảnh phụ")]
    public List<IFormFile> ImageFiles { get; set; } = [];

    public byte[] RowVersion { get; set; } = [];
}
