using System.ComponentModel.DataAnnotations;

namespace Lab2WebBanHang.Validation;

[AttributeUsage(AttributeTargets.Property)]
public sealed class AllowedExtensionsAttribute(params string[] extensions) : ValidationAttribute
{
    private readonly string[] _extensions = extensions.Select(x => x.ToLowerInvariant()).ToArray();

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null) return ValidationResult.Success;
        if (value is not IFormFile file) return ValidationResult.Success;

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        return _extensions.Contains(extension)
            ? ValidationResult.Success
            : new ValidationResult($"Chỉ chấp nhận: {string.Join(", ", _extensions)}");
    }
}
