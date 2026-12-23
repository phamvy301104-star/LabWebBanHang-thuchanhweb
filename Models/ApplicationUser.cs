using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace WebBanHang.Models;

public class ApplicationUser : IdentityUser
{
    [Required(ErrorMessage = "Vui lòng nhập họ tên")]
    [StringLength(100)]
    [Display(Name = "Họ tên")]
    public string FullName { get; set; } = string.Empty;

    [StringLength(250)]
    [Display(Name = "Địa chỉ")]
    public string? Address { get; set; }
}
