using Microsoft.AspNetCore.Identity;
using WebBanHang.Helpers;
using WebBanHang.Models;

namespace WebBanHang.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration, IHostEnvironment environment)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in new[] { SD.Role_Admin, SD.Role_Employee, SD.Role_Customer })
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        // Tài khoản mẫu chỉ tạo ở môi trường Development; mật khẩu lấy từ user-secrets.
        if (!environment.IsDevelopment()) return;

        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var adminEmail = configuration["Seed:AdminEmail"] ?? "admin@webbanhang.com";
        if (await userManager.FindByEmailAsync(adminEmail) is not null) return;

        var password = configuration["Seed:AdminPassword"];
        if (string.IsNullOrWhiteSpace(password)) return;

        var admin = new ApplicationUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true,
            FullName = "Quản trị viên"
        };

        var result = await userManager.CreateAsync(admin, password);
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));

        await userManager.AddToRoleAsync(admin, SD.Role_Admin);
    }
}
