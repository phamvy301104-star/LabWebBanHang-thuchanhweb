using System.ComponentModel.DataAnnotations;

namespace Lab2WebBanHang.Validation;

[AttributeUsage(AttributeTargets.Property)]
public sealed class MaxFileSizeAttribute(long maxBytes) : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null) return ValidationResult.Success;
        if (value is not IFormFile file) return ValidationResult.Success;

        return file.Length <= maxBytes
            ? ValidationResult.Success
            : new ValidationResult($"Dung lượng ảnh tối đa là {maxBytes / (1024 * 1024)} MB");
    }
}
